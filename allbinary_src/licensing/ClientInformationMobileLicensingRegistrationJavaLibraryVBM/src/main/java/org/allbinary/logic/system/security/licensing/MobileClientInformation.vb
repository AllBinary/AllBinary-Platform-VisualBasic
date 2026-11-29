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

    Public Class MobileClientInformation
        Inherits AbeClientInformation
        Public Const f_DESC As String = "Mobile"
        Public Shared f_ANDROID_DESC As String

        Shared Sub New()
            MobileClientInformation.f_ANDROID_DESC = "Android" & JR.str(MobileClientInformation.f_DESC)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal version As String, ByVal specialName As String, ByVal shortName As String)
            MyBase.New(name, version, JR.toString(New StringMaker().append(specialName).append(CommonSeps.getInstance().f_SPACE).append(PartnerIdentifierFileUtil.getInstance().[get]())), shortName)
        
        Dim [string] As String = Me.getSpecialName()
        Dim number As String = JString.substring([string], JString.length([string]) - 1)
        If JInteger.getInteger(number) Is Nothing Then
            Me.setHardSale(False)
        End If
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        If Me.isHardSale() Then
            Me.f_logUtil.putF("Use Hard Coded Selling", Me, commonStrings.f_CONSTRUCTOR)
        Else
            Me.f_logUtil.putF("Don't Use Hard Coded Selling", Me, commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Overrides Function toHashtable() As ABHashtable
        Dim hashtable As ABHashtable = MyBase.toHashtable()
        Dim registrationConfiguration As RegistrationConfiguration = RegistrationConfiguration.getInstance()
        hashtable.put(registrationConfiguration.f_NAME, registrationConfiguration.getRegistrationCode())
        Return hashtable
        End Function
    End Class

End Namespace

