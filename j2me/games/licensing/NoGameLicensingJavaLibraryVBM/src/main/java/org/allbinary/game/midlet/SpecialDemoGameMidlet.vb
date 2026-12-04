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

    Public Class SpecialDemoGameMidlet
        Inherits DemoGameMidlet
    

        Public Sub New(ByVal clientInformationFactory_ As ClientInformationFactory, ByVal licenseLoadingType_ As LicenseLoadingType, ByVal demoSetupFactory As LicensedDemoSetupFactory, ByVal licenseCheckRunnableFactory_ As LicenseCheckRunnableFactory)
            MyBase.New(clientInformationFactory_)
        
        End Sub
    

        Public Overridable Overloads Sub initView()
        End Sub
    

        Public Overloads Overrides Sub preInit()
        Call New LicenseServerInitFileUtil().init()
        End Sub
    End Class

End Namespace

