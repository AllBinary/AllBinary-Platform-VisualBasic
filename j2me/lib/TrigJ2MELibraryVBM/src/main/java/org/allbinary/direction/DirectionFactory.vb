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

    Public Class DirectionFactory
        Public f_NAME As String
        Public f_LEFT As Direction
        Public f_RIGHT As Direction
        Public f_DOWN As Direction
        Public f_UP As Direction
        Public f_UP_LEFT As Direction
        Public f_UP_RIGHT As Direction
        Public f_DOWN_LEFT As Direction
        Public f_DOWN_RIGHT As Direction
        Public f_NOT_BORDERED_WITH As Direction
        Public f_NO_DIRECTION As Direction
        Public f_TOP As Direction
        Public f_BOTTOM As Direction
        Public f_ALL_DIRECTION As Direction
        Public Shared f_instance As DirectionFactory

        Shared Sub New()
            DirectionFactory.f_instance = New DirectionFactory()
        End Sub

        Private Sub jfields_DirectionFactory()
            Me.f_NAME = "DIRECTION"
            Me.f_LEFT = New Direction(CommonPhoneStrings.getInstance().f_LEFT, "WEST", 0, 1)
            Me.f_RIGHT = New Direction(CommonPhoneStrings.getInstance().f_RIGHT, "EAST", 1, 0)
            Me.f_DOWN = New Direction(CommonPhoneStrings.getInstance().f_DOWN, "SOUTH", 2, 0)
            Me.f_UP = New Direction(CommonPhoneStrings.getInstance().f_UP, "NORTH", 3, 0)
            Me.f_NOT_BORDERED_WITH = New Direction("NOT_BORDERED_WITH", "NOT_BORDERED_WITH", 8, 0)
            Me.f_NO_DIRECTION = New Direction("NO_DIRECTION", "NO_DIRECTION", 9, 0)
            Me.f_TOP = New Direction("TOP", "TOP", 10, 0)
            Me.f_BOTTOM = New Direction("BOTTOM", "BOTTOM", 11, 0)
            Me.f_ALL_DIRECTION = New Direction("ALL_DIRECTION", "ALL_DIRECTION", 12, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As DirectionFactory
        Return DirectionFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DirectionFactory()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Me.f_UP_LEFT = New Direction("UP LEFT", JR.toString(stringBuffer.append(Me.f_UP.getOtherName()).append(commonSeps_.f_SPACE).append(Me.f_LEFT.getOtherName())), 4, 0)
        stringBuffer.delete(0, stringBuffer.length())
        Me.f_UP_RIGHT = New Direction("UP RIGHT", JR.toString(stringBuffer.append(Me.f_UP.getOtherName()).append(commonSeps_.f_SPACE).append(Me.f_RIGHT.getOtherName())), 5, 0)
        stringBuffer.delete(0, stringBuffer.length())
        Me.f_DOWN_LEFT = New Direction("DOWN LEFT", JR.toString(stringBuffer.append(Me.f_DOWN.getOtherName()).append(commonSeps_.f_SPACE).append(Me.f_LEFT.getOtherName())), 6, 0)
        stringBuffer.delete(0, stringBuffer.length())
        Me.f_DOWN_RIGHT = New Direction("DOWN RIGHT", JR.toString(stringBuffer.append(Me.f_DOWN.getOtherName()).append(commonSeps_.f_SPACE).append(Me.f_RIGHT.getOtherName())), 7, 0)
        End Sub
    End Class

End Namespace

