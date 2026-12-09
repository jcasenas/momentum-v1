# Moves the client (MomentumCRM) files into one folder per use case, updates MomentumCRM.csproj, and keeps git history.
# Run from the solution folder (the one that contains the MomentumCRM folder), with Visual Studio CLOSED.
# Nothing in the code changes: namespaces stay the same.

$ErrorActionPreference = "Stop"
$root = "MomentumCRM"
$csproj = Join-Path $root "MomentumCRM.csproj"
if (-not (Test-Path $csproj)) { throw "Run this from the solution folder: $csproj was not found." }
Copy-Item $csproj "$csproj.bak" -Force

$map = [ordered]@{
    "UserManagement" = @(
        "Forms\AgencyDialog",
        "Forms\AgencyEditDialog",
        "Forms\ChangePasswordDialog",
        "Forms\LoginForm",
        "Forms\PasswordDialog",
        "Forms\UserDialog",
        "Models\AgencyDto",
        "Models\LoginResponse",
        "Models\ProfileDto",
        "Models\UserDto",
        "Models\UserSession",
        "Services\AccountClient",
        "Services\AgencyClient",
        "Services\AuthClient",
        "Services\ProfileClient",
        "Services\UserClient",
        "UserControls\AgenciesScreen",
        "UserControls\ProfileScreen",
        "UserControls\UsersScreen"
    )
    "SubscriptionAndTerms" = @(
        "Forms\ChangePlanDialog",
        "Forms\PlanDialog",
        "Forms\PublishTermsDialog",
        "Forms\TermsDialog",
        "Helpers\PlatformInsights",
        "Models\FeaturesDto",
        "Models\PlatformDto",
        "Models\PlatformSubscriptionDto",
        "Models\SubscriptionDto",
        "Models\TermsDto",
        "Services\FeaturesClient",
        "Services\PlatformClient",
        "Services\SubscriptionClient",
        "UserControls\PlatformOverviewScreen",
        "UserControls\PlatformTermsScreen",
        "UserControls\SubscriptionPlansScreen",
        "UserControls\SubscriptionsScreen",
        "UserControls\SubscriptionTermsScreen"
    )
    "BranchManagement" = @(
        "Forms\BranchDialog",
        "Models\BranchDto",
        "Services\BranchClient"
    )
    "ContentRequestManagement" = @(
        "Forms\ContentRequestDialog",
        "Models\ContentRequestDto",
        "Services\ContentRequestClient",
        "UserControls\ContentRequestsScreen"
    )
    "ContentRequestApproval" = @(
        "Forms\ReviewDialog"
    )
    "PromotionManagement" = @(
        "Forms\PromotionDialog",
        "Models\PromotionDto",
        "Services\PromotionClient",
        "UserControls\PromotionsScreen"
    )
    "BIDashboard" = @(
        "Forms\ChartDetailDialog",
        "Helpers\DashboardInsights",
        "Models\DashboardDto",
        "Services\DashboardClient",
        "UserControls\DashboardScreen"
    )
    "ReportGeneration" = @(
        "Forms\ReportsForm",
        "Helpers\ReportPdf",
        "Models\ReportDto",
        "Services\ReportClient"
    )
    "CustomerManagement" = @(
        "Forms\CustomerDialog",
        "Models\CustomerDto",
        "Models\CustomerOption",
        "Models\ManagerDto",
        "Services\CustomerClient",
        "UserControls\CustomersScreen"
    )
    "RetainerAndContractManagement" = @(
        "Forms\ContractDialog",
        "Forms\RetainerDialog",
        "Forms\TierDialog",
        "Models\ContractDto",
        "Models\RetainerDto",
        "Models\RetainerOptionDto",
        "Models\TierDto",
        "Services\AgreementClient",
        "UserControls\RetainersContractsScreen"
    )
    "PaymentRecording" = @(
        "Forms\PaymentDialog",
        "Forms\VoidReasonDialog",
        "Models\NotificationDto",
        "Models\OverdueDto",
        "Models\PaymentDto",
        "Models\PaymentLedgerDto",
        "Models\PaymentPolicyDto",
        "Services\NotificationClient",
        "Services\PaymentClient",
        "Services\PaymentPolicyClient",
        "UserControls\NotificationsScreen",
        "UserControls\PaymentPolicyScreen",
        "UserControls\PaymentsScreen"
    )
    "FeedbackAndInquiryRecording" = @(
        "Forms\InteractionDialog",
        "Models\InteractionDto",
        "Models\InteractionKind",
        "Services\InteractionClient",
        "UserControls\FeedbackInquiriesScreen"
    )
    "ContentDeliverableSubmission" = @(
        "Forms\DeliverableActionDialog",
        "Forms\DeliverableDialog",
        "Forms\PlatformCaptionEditor",
        "Models\DeliverableDto",
        "Services\ProductionClient",
        "UserControls\ProductionScreen"
    )
    "Shared" = @(
        "Forms\ConnectionDialog",
        "Forms\ShellForm",
        "Forms\ViewDialog",
        "Models\ErrorResponse",
        "Models\SyncStatusDto",
        "Services\ApiClient",
        "Services\SyncClient",
        "UserControls\AgencySettingsScreen",
        "UserControls\INavigatingScreen",
        "UserControls\INavigatingWithPreset",
        "UserControls\PlaceholderScreen",
        "UserControls\ScreenBase",
        "UserControls\SettingsScreen",
        "UserControls\SettingsTabsScreen"
    )
    "Shared\Helpers" = @(
        "Helpers\App",
        "Helpers\Brand",
        "Helpers\F",
        "Helpers\LinkUtil",
        "Helpers\LocalDatabase",
        "Helpers\NativeMethods",
        "Helpers\Painter",
        "Helpers\PhoneFormats",
        "Helpers\PhoneInput",
        "Helpers\TextUtil",
        "Helpers\Theme"
    )
    "Shared\UIComponents" = @(
        "UIComponents\AvatarBox",
        "UIComponents\CardPanel",
        "UIComponents\ChartCard",
        "UIComponents\DialogBase",
        "UIComponents\FormDialog",
        "UIComponents\KpiStrip",
        "UIComponents\LogoMark",
        "UIComponents\NavButton",
        "UIComponents\NotificationBell",
        "UIComponents\PageHeader",
        "UIComponents\PagerBar",
        "UIComponents\PageTabs",
        "UIComponents\ScreenContracts",
        "UIComponents\StatStrip",
        "UIComponents\StyledButton",
        "UIComponents\TabStrip"
    )
}

$text = [System.IO.File]::ReadAllText((Resolve-Path $csproj))
$moved = 0
$updated = 0

foreach ($folder in $map.Keys) {
    $dest = Join-Path $root $folder
    New-Item -ItemType Directory -Force $dest | Out-Null

    foreach ($item in $map[$folder]) {
        $dir = Split-Path $item -Parent
        $name = Split-Path $item -Leaf
        $pattern = "^" + [regex]::Escape($name) + "\.(cs|Designer\.cs|resx)$"
        $files = Get-ChildItem (Join-Path $root $dir) -File | Where-Object { $_.Name -match $pattern }
        if (-not $files) { Write-Warning "Not found: $item"; continue }

        foreach ($f in $files) {
            git mv $f.FullName (Join-Path $dest $f.Name)
            if ($LASTEXITCODE -ne 0) { throw "git mv failed for $($f.FullName)" }
            $moved++

            # an older-style project lists every file: point it at the new place
            $old = 'Include="' + $dir + '\' + $f.Name + '"'
            $new = 'Include="' + $folder + '\' + $f.Name + '"'
            if ($text.Contains($old)) { $text = $text.Replace($old, $new); $updated++ }
        }
    }
}

[System.IO.File]::WriteAllText((Resolve-Path $csproj), $text, (New-Object System.Text.UTF8Encoding($true)))

# folders left empty (Forms, Models, Services, UserControls, Helpers, UIComponents)
foreach ($old in "Forms","Models","Services","UserControls","Helpers","UIComponents") {
    $p = Join-Path $root $old
    if ((Test-Path $p) -and -not (Get-ChildItem $p -Force)) { Remove-Item $p }
}

Write-Host "Moved $moved files. Updated $updated entries in MomentumCRM.csproj (backup: MomentumCRM.csproj.bak)."
if ($updated -eq 0) { Write-Host "No csproj entries changed: the project picks files up by itself, which is fine." }
