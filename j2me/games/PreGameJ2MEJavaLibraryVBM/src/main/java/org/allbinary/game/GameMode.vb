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

    Public Class GameMode
        Public f_name As String
        Public Shared f_NONE As GameMode
        Public Shared f_SERVER As GameMode
        Public Shared f_CLIENT As GameMode

        Shared Sub New()
            GameMode.f_NONE = New GameMode(StringUtil.getInstance().f_NULL_STRING)
            GameMode.f_SERVER = New GameMode("Server")
            GameMode.f_CLIENT = New GameMode("Client")
        End Sub

        Private Sub jfields_GameMode()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_GameMode()
        Me.setName(name)
        End Sub
    

        Public Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.getName()
        End Function
    End Class

End Namespace

