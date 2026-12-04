' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class DemoGameBehavior
        Public f_logUtil As LogUtil
        Public Shared f_instance As DemoGameBehavior

        Shared Sub New()
            DemoGameBehavior.f_instance = New DemoGameBehavior()
        End Sub

        Public Sub New()
            Me.jfields_DemoGameBehavior()
        End Sub

        Private Sub jfields_DemoGameBehavior()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DemoGameBehavior
        Return DemoGameBehavior.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Sub pause(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub unPause(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub updateTouch(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub updateScreenButtonPaintable(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.setTouchPaintableP(NullPaintable.getInstance())
        End Sub
    

        Public Overridable Overloads Sub setGameState(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub removeAllGameKeyInputListeners(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub updateEndGameProcessor(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub buildGame(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        End Sub
    

        Public Overridable Overloads Sub run(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.toString(GameTypeFactory.getInstance().f_BOT), Me, commonStrings_.f_RUN)
        End Sub
    

        Public Overridable Overloads Sub setHighScore(ByVal abeClientInformation As AbeClientInformationInterface, ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas, ByVal name As String, ByVal score As Long, ByVal autoSubmit As Boolean, ByVal isLast As Boolean)
        End Sub
    End Class

End Namespace

