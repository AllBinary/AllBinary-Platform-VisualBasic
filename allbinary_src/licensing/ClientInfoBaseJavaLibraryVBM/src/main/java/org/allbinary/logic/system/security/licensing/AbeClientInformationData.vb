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

    Public Class AbeClientInformationData
        Public f_KEY As String
        Public f_NAME As String
        Public f_VERSION As String
        Public f_SPECIALNAME As String
        Public f_LICENSEID As String
        Public f_LICENSE_TYPE As String
        Public f_PREVIOUSLICENSEID As String
        Public f_OSNAME As String
        Public f_OSARCH As String
        Public f_OSVERSION As String
        Public f_OS As String
        Public f_HARDWARE As String
        Public f_LICENSESERVERS As String
        Public f_NEWLICENSE As String
        Public f_ISNEW As String
        Public f_SPECIAL As String
        Public Shared f_instance As AbeClientInformationData

        Shared Sub New()
            AbeClientInformationData.f_instance = New AbeClientInformationData()
        End Sub

        Private Sub jfields_AbeClientInformationData()
            Me.f_KEY = "KEY"
            Me.f_NAME = "NAME"
            Me.f_VERSION = "VERSION"
            Me.f_SPECIALNAME = "SPECIALNAME"
            Me.f_LICENSEID = "LICENSEID"
            Me.f_LICENSE_TYPE = "LICENSETYPE"
            Me.f_PREVIOUSLICENSEID = "PREVIOUSLICENSEID"
            Me.f_OSNAME = "OSNAME"
            Me.f_OSARCH = "OSARCH"
            Me.f_OSVERSION = "OSVERSION"
            Me.f_OS = "OS"
            Me.f_HARDWARE = "HARDWARE"
            Me.f_LICENSESERVERS = "LICENSESERVERS"
            Me.f_NEWLICENSE = "NEWLICENSE"
            Me.f_ISNEW = "ISNEW"
            Me.f_SPECIAL = "SPECIAL"
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeClientInformationData
        Return AbeClientInformationData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbeClientInformationData()
        End Sub
    End Class

End Namespace

