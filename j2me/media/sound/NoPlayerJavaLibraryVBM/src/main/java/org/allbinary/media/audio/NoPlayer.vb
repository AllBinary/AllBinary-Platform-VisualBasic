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

    Public Class NoPlayer
        Inherits BasicPlayer
        Public Shared f_NO_PLAYER As NoPlayer

        Shared Sub New()
            NoPlayer.f_NO_PLAYER = New NoPlayer()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub close()
        End Sub
    

        Public Overloads Overrides Function getContentType() As String
        Return StringUtil.getInstance().f_NULL_STRING
        End Function
    

        Public Overloads Overrides Function getControl(ByVal controlType As String) As Control
        Return New NullControl()
        End Function
    

        Public Overloads Overrides Function getControls() As Control()
        Return New Control((0) - 1) {}
        End Function
    End Class

End Namespace

