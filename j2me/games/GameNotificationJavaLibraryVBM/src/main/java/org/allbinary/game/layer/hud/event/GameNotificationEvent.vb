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

    Public Class GameNotificationEvent
        Inherits AllBinaryEventObject
        Public f_string As String
        Public f_seconds As Object
        Public f_basicColor As BasicColor
        Public f_removeable As Object

        Private Sub jfields_GameNotificationEvent()
            Me.f_string = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_basicColor = BasicColorFactory.getInstance().f_BLACK
        End Sub
    

        Public Sub New(ByVal anyType As Object, ByVal string_ As String, ByVal seconds As Object, ByVal basicColor_ As BasicColor, ByVal permanent As Object)
            MyBase.New(anyType)
            Me.jfields_GameNotificationEvent()
        
        Me.setString(string_)
        Me.f_seconds = seconds
        Me.setBasicColorP(basicColor_)
        Me.f_removeable = permanent
        End Sub
    

        Public Overridable Overloads Function getString() As String
        Return Me.f_string
        End Function
    

        Public Overridable Overloads Function getSeconds() As Object
        Return Me.f_seconds
        End Function
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Function getPermanent() As Object
        Return Me.f_removeable
        End Function
    

        Public Overridable Overloads Sub setString(ByVal string_ As String)
        Me.f_string = string_
        End Sub
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    End Class

End Namespace

