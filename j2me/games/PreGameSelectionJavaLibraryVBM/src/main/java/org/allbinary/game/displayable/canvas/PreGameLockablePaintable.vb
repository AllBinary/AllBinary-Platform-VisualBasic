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

    Public Class PreGameLockablePaintable
        Inherits LockablePaintable
        Public f_halfWidth As Integer
        Public f_paintableForm As ScrollCurrentSelectionForm
    

        Public Sub New(ByVal paintableForm_ As ScrollCurrentSelectionForm, ByVal lockedIndex As Integer)
            MyBase.New(lockedIndex)
        
        Me.f_paintableForm = paintableForm_
        Me.f_halfWidth = GameFeatureImageCacheFactory.getInstance().getWithKey(LockedResources.getInstance().f_LOCKED_DEMO_GAME_FEATURE_RESOURCE).getWidth() \ 2
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics, ByVal currentIndex As Integer, ByVal x As Integer, ByVal y As Integer)
        If LockedUtil.getInstance().isLocked() AndAlso (Me.getPaintableForm().getSelectedIndex() >= Me.getLockedIndex()) Then
            Me.getAnimation().paintXY(graphics_, Me.getPaintableForm().getDx() - Me.f_halfWidth, Me.getPaintableForm().getDy() + 34)
        End If
        End Sub
    

        Public Overridable Overloads Function getPaintableForm() As ScrollCurrentSelectionForm
        Return Me.f_paintableForm
        End Function
    End Class

End Namespace

