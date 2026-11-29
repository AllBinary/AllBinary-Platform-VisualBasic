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

    Public Class NoGameGameNotificationHud
        Inherits GameNotificationHud
    

        Public Sub New()
            MyBase.New(BasicHudFactory.getInstance().f_TOPCENTER, BasicHudFactory.getInstance().f_HORIZONTAL, 2, BasicColorFactory.getInstance().f_RED)
        
        Me.f_updateMaxWidth = 40
        Me.f_updateMaxHeight = 14
        End Sub
    End Class

End Namespace

