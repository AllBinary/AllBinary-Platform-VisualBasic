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

    Public Class MotionGestureConfiguration
        Public f_diagonalMotionGestureAllowed As Boolean
        Public f_diagonalTolerance As Integer
        Public f_minimumMotionGesture As Integer
        Public f_button As String
        Public f_color As BasicColor
        Public f_executingActions As Boolean
        Public f_mouseButtonMask As Integer
        Public f_activeCommands As BasicArrayList

        Private Sub jfields_MotionGestureConfiguration()
            Me.f_diagonalMotionGestureAllowed = True
            Me.f_diagonalTolerance = 7
            Me.f_minimumMotionGesture = 9
            Me.f_button = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_color = BasicColorFactory.getInstance().f_BLUE
            Me.f_executingActions = True
            Me.f_mouseButtonMask = 0
            Me.f_activeCommands = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_MotionGestureConfiguration()
        End Sub
    

        Public Overridable Overloads Sub addMotionGestureAction(ByVal list As BasicArrayList, ByVal commandAction As CompleteMotionGestureInputEvent)
        Me.f_activeCommands.add(New MotionGestureToMotionGestureActionAssociation(list, commandAction))
        End Sub
    

        Public Overridable Overloads Sub clearMotionGestureAction()
        Me.f_activeCommands.clear()
        End Sub
    

        Public Overridable Overloads Function getAssociateCommandActionsList() As BasicArrayList
        Return Me.f_activeCommands
        End Function
    

        Public Overridable Overloads Function isDiagonalMotionGestureAllowed() As Boolean
        Return Me.f_diagonalMotionGestureAllowed
        End Function
    

        Public Overridable Overloads Function isExecutingActionsAllowed() As Boolean
        Return Me.f_executingActions
        End Function
    

        Public Overridable Overloads Sub setExecutingActionsAllowed(ByVal executingActionAllowed As Boolean)
        Me.f_executingActions = executingActionAllowed
        End Sub
    

        Public Overridable Overloads Sub setDiagonalMotionGestureAllowed(ByVal diagonalMotionGestureAllowed As Boolean)
        Me.f_diagonalMotionGestureAllowed = diagonalMotionGestureAllowed
        End Sub
    

        Public Overridable Overloads Function getDiagonalTolerance() As Integer
        Return Me.f_diagonalTolerance
        End Function
    

        Public Overridable Overloads Sub setDiagonalTolerance(ByVal diagonalTolerance As Integer)
        Me.f_diagonalTolerance = diagonalTolerance
        End Sub
    

        Public Overridable Overloads Function getMinimumMotionGesture() As Integer
        Return Me.f_minimumMotionGesture
        End Function
    

        Public Overridable Overloads Sub setMinimumMotionGesture(ByVal minimumMotionGesture As Integer)
        Me.f_minimumMotionGesture = minimumMotionGesture
        End Sub
    

        Public Overridable Overloads Function getButton() As String
        Return Me.f_button
        End Function
    

        Public Overridable Overloads Sub setButton(ByVal button As String)
        Me.f_button = button
        End Sub
    

        Public Overridable Overloads Function getColor() As BasicColor
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color As BasicColor)
        Me.f_color = color
        End Sub
    

        Public Overridable Overloads Function getMouseButtonMask() As Integer
        Return Me.f_mouseButtonMask
        End Function
    

        Public Overridable Overloads Sub setMouseButtonMask(ByVal mouseButtonMask As Integer)
        Me.f_mouseButtonMask = mouseButtonMask
        End Sub
    End Class

End Namespace

