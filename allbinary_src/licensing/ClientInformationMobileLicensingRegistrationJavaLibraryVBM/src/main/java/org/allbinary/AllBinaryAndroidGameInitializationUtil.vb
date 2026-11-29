' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class AllBinaryAndroidGameInitializationUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init()
        Dim resourceUtil As ResourceUtil = ResourceUtil.getInstance()
        Dim androidResources As AndroidResources = AndroidResources.getInstance()
        Dim licenseInitInfoUtil As LicenseInitInfoUtil = LicenseInitInfoUtil.getInstance()
        resourceUtil.addResource(licenseInitInfoUtil.f_INITFILENAME, JInteger.valueOf(AndroidResources.f_raw.f_licenseinitdata))
        resourceUtil.addResource(PartnerIdentifierFileUtil.getInstance().f_FILE_NAME, JInteger.valueOf(AndroidResources.f_raw.f_partner))
        resourceUtil.addResource(licenseInitInfoUtil.f_ABOUT, JInteger.valueOf(AndroidResources.f_raw.f_about))
        End Sub
    End Class

End Namespace

