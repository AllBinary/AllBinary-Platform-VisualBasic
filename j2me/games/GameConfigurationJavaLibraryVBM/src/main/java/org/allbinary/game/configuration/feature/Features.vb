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

    Public Class Features
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_list As BasicArrayList
        Public f_defaultList As BasicArrayList
        Public Shared f_SINGLETON As Object

        Shared Sub New()
            Features.f_SINGLETON = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_Features()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As Features
        If JR.same(Features.f_SINGLETON, NullUtil.getInstance().f_NULL_OBJECT) Then
            Features.f_SINGLETON = New Features()
        End If
        Return CType(Features.f_SINGLETON, Features)
        End Function
    

        Public Sub New()
            Me.jfields_Features()
        Me.f_list = New BasicArrayListD()
        Me.f_defaultList = New BasicArrayListD()
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub addDefault(ByVal gameFeature_ As Feature)
        Me.add(gameFeature_)
        If Not (Me.f_defaultList.contains(gameFeature_)) Then
            Me.f_defaultList.add(gameFeature_)
        End If
        End Sub
    

        Public Overridable Overloads Sub add(ByVal gameFeature_ As Feature)
        If Not (Me.f_list.contains(gameFeature_)) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(JR.toString(gameFeature_))), Me, Me.f_commonStrings.f_ADD)
            Me.f_list.add(gameFeature_)
            GameFeatureEventHandler.getInstance().fireEvent(New GameFeatureEvent(gameFeature_, JR.toString(gameFeature_)))
        End If
        End Sub
    

        Public Overridable Overloads Sub removeDefault(ByVal gameFeature_ As Feature)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(JR.toString(gameFeature_))), Me, "removeDefault")
        Me.remove(gameFeature_)
        Me.f_defaultList.remove(gameFeature_)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal gameFeature_ As Feature)
        If Me.f_list.contains(gameFeature_) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_REMOVE)
            Me.f_list.remove(gameFeature_)
            GameFeatureEventHandler.getInstance().fireEvent(New GameFeatureEvent(gameFeature_, JR.toString(gameFeature_)))
        End If
        End Sub
    

        Public Overloads Sub init()
        Try
            Dim gameFeatureFactory_ As GameFeatureFactory = GameFeatureFactory.getInstance()
            Dim inputFeatureFactory_ As InputFeatureFactory = InputFeatureFactory.getInstance()
            Dim sensorFeatureFactory_ As SensorFeatureFactory = SensorFeatureFactory.getInstance()
            Dim touchFeatureFactory_ As TouchFeatureFactory = TouchFeatureFactory.getInstance()
            Me.addDefault(gameFeatureFactory_.f_ARTIFICIAL_INTELLEGENCE_PROCESSOR)
            Me.addDefault(gameFeatureFactory_.f_COLLIDABLE_INTERFACE_LAYER_PROCESSOR)
            Me.addDefault(gameFeatureFactory_.f_GAME_INPUT_LAYER_PROCESSOR)
            Me.addDefault(gameFeatureFactory_.f_TICKABLE_LAYER_PROCESSOR)
            Me.addDefault(inputFeatureFactory_.f_MULTI_KEY_PRESS)
            Me.addDefault(inputFeatureFactory_.f_REMOVE_DUPLICATE_KEY_PRESSES)
            Me.addDefault(gameFeatureFactory_.f_SCREEN_SHAKE)
            Me.addDefault(gameFeatureFactory_.f_POST_IMAGE_LOADING_MODIFICATION)
            Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
            If operatingSystemInterface_.isOverScan() Then
                Me.addDefault(sensorFeatureFactory_.f_NO_ORIENTATION)
                Me.addDefault(touchFeatureFactory_.f_HIDE_SCREEN_BUTTONS)
            Else
                Me.addDefault(sensorFeatureFactory_.f_ORIENTATION_SENSORS)
                Me.addDefault(touchFeatureFactory_.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS)
            End If
            Me.addDefault(touchFeatureFactory_.f_TOUCH_ENABLED)
            Me.addDefault(MainFeatureFactory.getInstance().f_FULL_SCREEN)
            Me.addDefault(MainFeatureFactory.getInstance().f_LOAD_ONDEMAND)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function isDefault(ByVal gameFeature_ As Feature) As Boolean
        Return Me.f_defaultList.contains(gameFeature_)
        End Function
    

        Public Overridable Overloads Function isFeature(ByVal gameFeature_ As Feature) As Boolean
        Return Me.f_list.contains(gameFeature_)
        End Function
    

        Public Overridable Overloads Sub toggle(ByVal gameFeature_ As Feature)
        If Me.isFeature(gameFeature_) Then
            Me.remove(gameFeature_)
        Else
            Me.add(gameFeature_)
        End If
        End Sub
    End Class

End Namespace

