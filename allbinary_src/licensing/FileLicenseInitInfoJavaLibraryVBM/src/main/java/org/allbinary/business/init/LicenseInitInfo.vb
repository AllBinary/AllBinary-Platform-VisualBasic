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

    Public Class LicenseInitInfo
        Public f_id As String
        Public f_serverVector As BasicArrayList

        Private Sub jfields_LicenseInitInfo()
            Me.f_id = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_serverVector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_LicenseInitInfo()
        End Sub
    

        Public Overridable Overloads Function getLicenseId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getServer(ByVal index As Integer) As String
        Return CType(Me.f_serverVector.f_objectArray(index), String)
        End Function
    

        Public Overridable Overloads Function getNumberOfServers() As Integer
        Return Me.f_serverVector.size()
        End Function
    

        Public Overridable Overloads Sub setLicenseId(ByVal value As String)
        Me.f_id = value
        End Sub
    

        Public Overridable Overloads Sub clearServers()
        Me.f_serverVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub setServer(ByVal value As String, ByVal index As Integer)
        Me.f_serverVector.addAt(index, value)
        End Sub
    

        Public Overridable Overloads Sub addServer(ByVal value As String)
        Me.f_serverVector.add(value)
        End Sub
    

        Public Overridable Overloads Function getServerList() As BasicArrayList
        Return Me.f_serverVector
        End Function
    

        Public Overridable Overloads Sub setServerList(ByVal servers As BasicArrayList)
        If JR.same(DebugFactory.getInstance(), NoDebug.getInstance()) Then
            Me.f_serverVector = servers
        End If
        End Sub
    End Class

End Namespace

