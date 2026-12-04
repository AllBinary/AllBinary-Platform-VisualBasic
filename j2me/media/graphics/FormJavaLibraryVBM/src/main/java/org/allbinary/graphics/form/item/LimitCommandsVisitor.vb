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

    Public Class LimitCommandsVisitor
        Inherits Visitor
        Public f_isNotSmallDisplay As Boolean
    

        Public Sub New()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_isNotSmallDisplay = (displayInfo.isPortrait() AndAlso (displayInfo.getLastHeight() > ScreenInfo.getInstance().f_SMALL_WIDTH)) OrElse ((Not (displayInfo.isPortrait())) AndAlso (displayInfo.getLastHeight() > ScreenInfo.getInstance().f_SMALL_HEIGHT))
        End Sub
    

        Public Overloads Overrides Function visit(ByVal anyType As Object) As Object
        Dim command_ As Command = CType(anyType, Command)
        Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
        If ((Me.f_isNotSmallDisplay OrElse (command_.getPriority() = 1)) OrElse (JR.same(command_, GameCommandsFactory.getInstance().f_EXIT_COMMAND))) OrElse (JR.same(command_, GameCommandsFactory.getInstance().f_EXIT_WITHOUT_PROGRESS_COMMAND)) Then
            Return booleanFactory_.f_TRUE
        Else
            Return booleanFactory_.f_FALSE
        End If
        End Function
    End Class

End Namespace

