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

    Public Class DisplayInfoSingleton
        Public f_logUtil As LogUtil
        Public f_commonLabels As CommonLabels
        Public f_commonSeps As CommonSeps
        Public f_commonStrings As CommonStrings
        Public f_ORIENTATION As String
        Public f_ADJUSTING_FOR_SCALING_IN_PORTRAIT As String
        Public f_ADJUSTING_FOR_SCALING_IN_LANDSCAPE As String
        Public f_last_u0 As Integer()
        Public f_lastHalf As Integer()
        Public f_full_u0 As Integer()
        Public f_top As Integer
        Public f_left As Integer
        Public f_xOffset As Integer
        Public f_yOffset As Integer
        Public f_scaleLargestTo As Single
        Public f_WIDTH As Integer
        Public f_HEIGHT As Integer
        Public f_CUSTOM_WIDTH As Integer
        Public f_CUSTOM_HEIGHT As Integer
        Public f_scalableListener As BaseScalable
        Public f_displayRatio As Single
        Public f_ratio As Single
        Public f_SET_LAST_SIZE_METHOD_NAME As String
        Public f_FULL_WIDTH As String
        Public f_FULL_HEIGHT As String
        Public f_LAST_WIDTH As String
        Public f_LAST_HEIGHT As String
        Public f_PORTRAIT As String
        Public f_LANDSCAPE As String
        Public f_displayChangeEvent As DisplayChangeEvent
        Public f_FIRE_METHOD_NAME As String
        Public f_REASON As String
        Public f_UPDATE_FROM_ORIENTATION_CHANGE As String
        Public f_list As BasicArrayList
        Public f_DISPLAY_INFO As String
        Public f_FULL_u4 As String
        Public f_LAST_u4 As String
        Public f_LAST_HALF As String
        Public Shared f_SINGLETON As DisplayInfoSingleton

        Shared Sub New()
            DisplayInfoSingleton.f_SINGLETON = New DisplayInfoSingleton()
        End Sub

        Private Sub jfields_DisplayInfoSingleton()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonLabels = CommonLabels.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ORIENTATION = "ORIENTATION"
            Me.f_ADJUSTING_FOR_SCALING_IN_PORTRAIT = "Adjusting for Scaling in portrait display ratio: "
            Me.f_ADJUSTING_FOR_SCALING_IN_LANDSCAPE = "Adjusting for Scaling in landscape display ratio: "
            Me.f_last_u0 = New Integer((4) - 1) {}
            Me.f_lastHalf = New Integer((4) - 1) {}
            Me.f_full_u0 = New Integer((4) - 1) {}
            Me.f_WIDTH = 0
            Me.f_HEIGHT = 1
            Me.f_CUSTOM_WIDTH = 2
            Me.f_CUSTOM_HEIGHT = 3
            Me.f_scalableListener = New BaseScalable()
            Me.f_ratio = 1.0F
            Me.f_SET_LAST_SIZE_METHOD_NAME = "setLastSize"
            Me.f_FULL_WIDTH = " FullWidth: "
            Me.f_FULL_HEIGHT = " FullHeight: "
            Me.f_LAST_WIDTH = "LastWidth: "
            Me.f_LAST_HEIGHT = " LastHeight: "
            Me.f_PORTRAIT = "Portrait"
            Me.f_LANDSCAPE = "Landscape"
            Me.f_displayChangeEvent = New DisplayChangeEvent(Me)
            Me.f_FIRE_METHOD_NAME = "fire"
            Me.f_REASON = "reason: "
            Me.f_UPDATE_FROM_ORIENTATION_CHANGE = "Updating from Orientation Change "
            Me.f_list = New BasicArrayListD()
            Me.f_DISPLAY_INFO = "Display Info: "
            Me.f_FULL_u4 = "full"
            Me.f_LAST_u4 = "last"
            Me.f_LAST_HALF = "lastHalf"
        End Sub
    

        Public Shared Overloads Function getInstance() As DisplayInfoSingleton
        Return DisplayInfoSingleton.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_DisplayInfoSingleton()
        Dim size As Integer = Me.f_last_u0.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_last_u0(index) = 0
            Me.f_lastHalf(index) = 0
            Me.f_full_u0(index) = 0
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If AndroidUtil.isAndroid() Then
            Me.f_scaleLargestTo = CSng(640)
        Else
            Me.f_scaleLargestTo = CSng(1080)
        End If
        End Sub
    

        Public Overridable Overloads Function getLastHalf() As Integer()
        Return Me.f_lastHalf
        End Function
    

        Public Overridable Overloads Function getLast() As Integer()
        Return Me.f_last_u0
        End Function
    

        Public Overridable Overloads Function getFull() As Integer()
        Return Me.f_full_u0
        End Function
    

        Public Overridable Overloads Function getScaleLargestTo() As Single
        Return Me.f_scaleLargestTo
        End Function
    

        Public Overridable Overloads Sub setScaleLargestTo(ByVal scaleLargestTo As Integer)
        Me.f_scaleLargestTo = CSng(scaleLargestTo)
        End Sub
    

        Public Overridable Overloads Sub setLastSize(ByVal aLastWidth As Integer, ByVal aLastHeight As Integer, ByVal reason As String)
        If (Me.f_full_u0(Me.f_WIDTH) <> aLastWidth) OrElse (Me.f_full_u0(Me.f_HEIGHT) <> aLastHeight) Then
            Me.setLastSizeForce(aLastWidth, aLastHeight, reason)
        End If
        End Sub
    

        Public Overloads Sub setLastSizeForce(ByVal aLastWidth As Integer, ByVal aLastHeight As Integer, ByVal reason As String)
        Dim stringMaker_ As StringMaker = New StringMaker()
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(CommonLabels.getInstance().f_START_LABEL).append(reason)), Me, Me.f_SET_LAST_SIZE_METHOD_NAME)
        Dim aFullWidth As Integer = aLastWidth
        Dim aFullHeight As Integer = aLastHeight
        stringMaker_.delete(0, stringMaker_.length())
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_FULL_WIDTH).appendint(aFullWidth).append(Me.f_FULL_HEIGHT).appendint(aFullHeight).append(JR.toString(Me))), Me, Me.f_SET_LAST_SIZE_METHOD_NAME)
        Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
        If operatingSystemInterface_.isOverScan() Then
            aLastWidth = (aLastWidth * operatingSystemInterface_.getOverScanXPercent()) \ 100
            aLastHeight = (aLastHeight * operatingSystemInterface_.getOverScanYPercent()) \ 100
        End If
        If operatingSystemInterface_.isScalable() Then
            If Me.isPortraitWH(aLastWidth, aLastHeight) Then
                If aLastHeight > Me.f_scaleLargestTo Then
                    Me.f_displayRatio = Me.f_scaleLargestTo / aLastHeight
                    Me.f_ratio = aLastHeight / Me.f_scaleLargestTo
                    stringMaker_.delete(0, stringMaker_.length())
                    Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_ADJUSTING_FOR_SCALING_IN_PORTRAIT).appendfloat(Me.f_displayRatio)), Me, Me.f_SET_LAST_SIZE_METHOD_NAME)
                    aLastWidth = JR.d2i((aLastWidth * Me.f_displayRatio))
                    aLastHeight = JR.d2i((aLastHeight * Me.f_displayRatio))
                    Me.f_scalableListener.scale(Me.f_ratio)
                Else
                    Me.f_ratio = 1.0F
                    Me.f_scalableListener.scale(Me.f_ratio)
                End If
            Else
                If aLastWidth > Me.f_scaleLargestTo Then
                    Me.f_displayRatio = Me.f_scaleLargestTo / aLastWidth
                    Me.f_ratio = aLastWidth / Me.f_scaleLargestTo
                    stringMaker_.delete(0, stringMaker_.length())
                    Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_ADJUSTING_FOR_SCALING_IN_LANDSCAPE).appendfloat(Me.f_displayRatio)), Me, Me.f_SET_LAST_SIZE_METHOD_NAME)
                    aLastWidth = JR.d2i((aLastWidth * Me.f_displayRatio))
                    aLastHeight = JR.d2i((aLastHeight * Me.f_displayRatio))
                    Me.f_scalableListener.scale(Me.f_ratio)
                Else
                    Me.f_ratio = 1.0F
                    Me.f_scalableListener.scale(Me.f_ratio)
                End If
            End If
        End If
        stringMaker_.delete(0, stringMaker_.length())
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_LAST_WIDTH).appendint(aLastWidth).append(Me.f_LAST_HEIGHT).appendint(aLastHeight)), Me, Me.f_SET_LAST_SIZE_METHOD_NAME)
        Me.f_xOffset = aFullWidth - aLastWidth
        Me.f_yOffset = aFullHeight - aLastHeight
        Me.f_left = Me.f_scalableListener.getLeft(Me.f_xOffset)
        Me.f_top = Me.f_scalableListener.getTop(Me.f_yOffset)
        Me.f_full_u0(Me.f_WIDTH) = aFullWidth
        Me.f_full_u0(Me.f_HEIGHT) = aFullHeight
        Me.f_last_u0(Me.f_WIDTH) = aLastWidth
        Me.f_lastHalf(Me.f_WIDTH) = (Me.f_last_u0(Me.f_WIDTH) >> 1)
        Me.f_last_u0(Me.f_HEIGHT) = aLastHeight
        Me.f_lastHalf(Me.f_HEIGHT) = (Me.f_last_u0(Me.f_HEIGHT) >> 1)
        SWTJOGLProcessor.getInstance().setCustom(aLastWidth, aLastHeight, Me.f_ratio)
        Me.add(Me.f_SET_LAST_SIZE_METHOD_NAME)
        End Sub
    

        Public Overridable Overloads Function isPortraitWH(ByVal lastWidth As Integer, ByVal lastHeight As Integer) As Boolean
        If lastHeight > lastWidth Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isPortrait() As Boolean
        Return Me.isPortraitWH(Me.f_last_u0(Me.f_WIDTH), Me.f_last_u0(Me.f_HEIGHT))
        End Function
    

        Public Overridable Overloads Sub add(ByVal reason As String)
        Dim stringMaker_ As StringMaker = New StringMaker()
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_REASON).append(reason)), Me, Me.f_FIRE_METHOD_NAME)
        stringMaker_.delete(0, stringMaker_.length())
        Me.f_logUtil.putF(Me.toStringAppend(stringMaker_), Me, Me.f_FIRE_METHOD_NAME)
        Me.f_list.add(reason)
        End Sub
    

        Public Overridable Overloads Sub process()
        Try
            If Me.f_list.size() > 0 Then
                Me.processForced()
            End If
            Me.f_list.clear()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_FIRE_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub processForced()
        Try
            Dim swtJOGLProcessor_ As SWTJOGLProcessor = SWTJOGLProcessor.getInstance()
            swtJOGLProcessor_.clear()
            DisplayChangeEventHandler.getInstance().fireEvent(Me.f_displayChangeEvent)
            LastDisplayChangeEventHandler.getInstance().fireEvent(Me.f_displayChangeEvent)
            swtJOGLProcessor_.onSurfaceChanged()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_FIRE_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal displayable_ As Displayable, ByVal reason As String)
        Dim aLastWidth As Integer = displayable_.getWidth()
        Dim aLastHeight As Integer = displayable_.getHeight()
        Dim aFullWidth As Integer = aLastWidth
        Dim aFullHeight As Integer = aLastHeight
        Dim stringMaker_ As StringMaker = New StringMaker()
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(CommonLabels.getInstance().f_START_LABEL).append(reason).append(Me.f_LAST_WIDTH).appendint(aLastWidth).append(Me.f_LAST_HEIGHT).appendint(aLastHeight).append(Me.f_commonSeps.f_SPACE).append(JR.toString(Me))), Me, Me.f_commonStrings.f_UPDATE)
        If (aLastWidth > 0) AndAlso (aLastHeight > 0) Then
            Dim features_ As Features = Features.getInstance()
            Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            If ((Not (features_.isDefault(openGLFeatureFactory_.f_OPENGL))) OrElse (Me.f_last_u0(Me.f_WIDTH) <> aLastWidth)) OrElse (Me.f_last_u0(Me.f_HEIGHT) <> aLastHeight) Then
                stringMaker_.delete(0, stringMaker_.length())
                Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_UPDATE_FROM_ORIENTATION_CHANGE)), Me, Me.f_commonStrings.f_UPDATE)
                Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
                If operatingSystemInterface_.isOverScan() Then
                    aLastWidth = (aLastWidth * operatingSystemInterface_.getOverScanXPercent()) \ 100
                    aLastHeight = (aLastHeight * operatingSystemInterface_.getOverScanYPercent()) \ 100
                End If
                If operatingSystemInterface_.isScalable() Then
                    If Me.isPortraitWH(aLastWidth, aLastHeight) Then
                        If aLastHeight > Me.f_scaleLargestTo Then
                            Me.f_displayRatio = Me.f_scaleLargestTo / aLastHeight
                            Me.f_ratio = aLastHeight / Me.f_scaleLargestTo
                            stringMaker_.delete(0, stringMaker_.length())
                            Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_ADJUSTING_FOR_SCALING_IN_PORTRAIT).appendfloat(Me.f_displayRatio)), Me, Me.f_commonStrings.f_UPDATE)
                            aLastWidth = JR.d2i((aLastWidth * Me.f_displayRatio))
                            aLastHeight = JR.d2i((aLastHeight * Me.f_displayRatio))
                            Me.f_scalableListener.scale(Me.f_ratio)
                        Else
                            Me.f_ratio = 1.0F
                            Me.f_scalableListener.scale(Me.f_ratio)
                        End If
                    Else
                        If aLastWidth > Me.f_scaleLargestTo Then
                            Me.f_displayRatio = Me.f_scaleLargestTo / aLastWidth
                            Me.f_ratio = aLastWidth / Me.f_scaleLargestTo
                            stringMaker_.delete(0, stringMaker_.length())
                            Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_ADJUSTING_FOR_SCALING_IN_LANDSCAPE).appendfloat(Me.f_displayRatio)), Me, Me.f_commonStrings.f_UPDATE)
                            aLastWidth = JR.d2i((aLastWidth * Me.f_displayRatio))
                            aLastHeight = JR.d2i((aLastHeight * Me.f_displayRatio))
                            Me.f_scalableListener.scale(Me.f_ratio)
                        Else
                            Me.f_ratio = 1.0F
                            Me.f_scalableListener.scale(Me.f_ratio)
                        End If
                    End If
                End If
                stringMaker_.delete(0, stringMaker_.length())
                Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_UPDATE_FROM_ORIENTATION_CHANGE).append(Me.f_LAST_WIDTH).appendint(aLastWidth).append(Me.f_LAST_HEIGHT).appendint(aLastHeight)), Me, Me.f_commonStrings.f_UPDATE)
                Me.f_xOffset = aFullWidth - aLastWidth
                Me.f_yOffset = aFullHeight - aLastHeight
                Me.f_left = Me.f_scalableListener.getLeft(Me.f_xOffset)
                Me.f_top = Me.f_scalableListener.getTop(Me.f_yOffset)
                Me.f_full_u0(Me.f_WIDTH) = aFullWidth
                Me.f_full_u0(Me.f_HEIGHT) = aFullHeight
                Me.f_last_u0(Me.f_WIDTH) = aLastWidth
                Me.f_lastHalf(Me.f_WIDTH) = (Me.f_last_u0(Me.f_WIDTH) >> 1)
                Me.f_last_u0(Me.f_HEIGHT) = aLastHeight
                Me.f_lastHalf(Me.f_HEIGHT) = (Me.f_last_u0(Me.f_HEIGHT) >> 1)
                SWTJOGLProcessor.getInstance().setCustom(aLastWidth, aLastHeight, Me.f_ratio)
                Me.add(Me.f_commonStrings.f_UPDATE)
            End If
        End If
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Return Me.toStringAppend(stringBuffer)
        End Function
    

        Public Overridable Overloads Function toStringAppend(ByVal stringBuffer As StringMaker) As String
        stringBuffer.append(Me.f_DISPLAY_INFO)
        stringBuffer.append(Me.f_FULL_u4)
        stringBuffer.append(Me.f_commonLabels.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.f_full_u0(Me.f_WIDTH))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_FULL_u4)
        stringBuffer.append(Me.f_commonLabels.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.f_full_u0(Me.f_HEIGHT))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_LAST_u4)
        stringBuffer.append(Me.f_commonLabels.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.f_last_u0(Me.f_WIDTH))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_LAST_u4)
        stringBuffer.append(Me.f_commonLabels.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.f_last_u0(Me.f_HEIGHT))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_LAST_HALF)
        stringBuffer.append(Me.f_commonLabels.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.f_lastHalf(Me.f_WIDTH))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_LAST_HALF)
        stringBuffer.append(Me.f_commonLabels.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.f_lastHalf(Me.f_HEIGHT))
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(If(Me.isPortrait(), Me.f_PORTRAIT, Me.f_LANDSCAPE))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getTop() As Integer
        Return Me.f_top
        End Function
    

        Public Overridable Overloads Function getLeft() As Integer
        Return Me.f_left
        End Function
    

        Public Overridable Overloads Function getLastWidth() As Integer
        Return Me.f_last_u0(Me.f_WIDTH)
        End Function
    

        Public Overridable Overloads Function getLastHeight() As Integer
        Return Me.f_last_u0(Me.f_HEIGHT)
        End Function
    

        Public Overridable Overloads Function getLastHalfWidth() As Integer
        Return Me.f_lastHalf(Me.f_WIDTH)
        End Function
    

        Public Overridable Overloads Function getLastHalfHeight() As Integer
        Return Me.f_lastHalf(Me.f_HEIGHT)
        End Function
    

        Public Overridable Overloads Function getCustomLastWidth() As Integer
        Return Me.f_last_u0(Me.f_CUSTOM_WIDTH)
        End Function
    

        Public Overridable Overloads Function getCustomLastHeight() As Integer
        Return Me.f_last_u0(Me.f_CUSTOM_HEIGHT)
        End Function
    

        Public Overridable Overloads Function getRawLastWidth() As Integer
        Return Me.f_last_u0(Me.f_WIDTH)
        End Function
    

        Public Overridable Overloads Function getRawLastHeight() As Integer
        Return Me.f_last_u0(Me.f_HEIGHT)
        End Function
    

        Public Overridable Overloads Sub setCustom(ByVal width As Integer, ByVal height As Integer)
        Me.f_last_u0(Me.f_CUSTOM_WIDTH) = width
        Me.f_lastHalf(Me.f_CUSTOM_WIDTH) = (Me.f_last_u0(Me.f_CUSTOM_WIDTH) >> 1)
        Me.f_last_u0(Me.f_CUSTOM_HEIGHT) = height
        Me.f_lastHalf(Me.f_CUSTOM_HEIGHT) = (Me.f_last_u0(Me.f_CUSTOM_HEIGHT) >> 1)
        End Sub
    

        Public Overridable Overloads Sub setScalableListener(ByVal scalableListener_ As BaseScalable)
        Me.f_scalableListener = scalableListener_
        End Sub
    

        Public Overridable Overloads Function getScalableListener() As ScalableListener
        Return Me.f_scalableListener
        End Function
    

        Public Overridable Overloads Function getRatio() As Single
        Return Me.f_ratio
        End Function
    

        Public Overridable Overloads Function getDisplayRatio() As Single
        Return Me.f_displayRatio
        End Function
    

        Public Overridable Overloads Sub setOffset(ByVal left As Integer, ByVal top As Integer)
        Me.f_left = left
        End Sub
    

        Public Overridable Overloads Function getxOffset() As Integer
        Return Me.f_xOffset
        End Function
    

        Public Overridable Overloads Function getyOffset() As Integer
        Return Me.f_yOffset
        End Function
    End Class

End Namespace

