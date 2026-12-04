' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSLayerCostAnimation
        Inherits Animation
        Implements TechEventListenerInterface, UpdateMyFontInterface
        Public f_logUtil As LogUtil
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_DOLLAR As String
        Public f_image As Image
        Public f_layerInterfaceFactoryInterface As CostLayerInterfaceFactoryInterface
        Public f_myFontProcessor As MyFontProcessor
        Public f_costString As Char()
        Public f_len As Integer
        Public f_adjustedCostX As Integer
        Public f_fontHeight As Integer

        Private Sub jfields_RTSLayerCostAnimation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(10000)
            Me.f_DOLLAR = "$"
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_costString = NullUtil.getInstance().f_NULL_CHAR_ARRAY
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal layerInterfaceFactoryInterface_ As CostLayerInterfaceFactoryInterface)
            Me.jfields_RTSLayerCostAnimation()
        Me.f_image = image_
        Me.f_layerInterfaceFactoryInterface = layerInterfaceFactoryInterface_
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_adjustedCostX = font_.stringWidth(Me.f_DOLLAR)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal [event] As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onTechEvent(ByVal [event] As AllBinaryEventObject)
        Try
            Me.update()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "onTechEvent", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update()
        Me.f_len = 0
        Me.f_costString = Me.f_primitiveLongUtil.getCharArray(Me.f_layerInterfaceFactoryInterface.getCost())
        Me.f_len = Me.f_primitiveLongUtil.getCurrentTotalDigits()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        MyBase.paintXY(graphics_, x, y)
        Dim adjustedCostY As Integer = Me.f_image.getHeight() - Me.f_fontHeight
        Dim xa As Integer = x + 2
        graphics_.drawString(Me.f_DOLLAR, xa, y + adjustedCostY, 0)
        graphics_.drawChars(Me.f_costString, 0, Me.f_len, x + Me.f_adjustedCostX, y + adjustedCostY, 0)
        End Sub

        Private Sub jimpl_TechEventListenerInterface_onTechEvent_1(ByVal jp0 As AllBinaryEventObject) Implements TechEventListenerInterface.onTechEvent
            Me.onTechEvent(jp0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

