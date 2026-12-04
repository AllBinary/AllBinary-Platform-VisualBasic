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

    Public Class OpenGLConfiguration
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_opengl As Boolean
        Public f_type As OpenGLFeature
        Public f_imageColor As OpenGLFeature
        Public f_color As OpenGLFeature
        Public f_versionSelector As OpenGLFeature
        Public Shared f_instance As Object

        Shared Sub New()
            OpenGLConfiguration.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_OpenGLConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_opengl = False
            Me.f_type = OpenGLFeatureFactory.getInstance().f_OPENGL_AS_GAME_THREAD
            Me.f_imageColor = OpenGLFeatureFactory.getInstance().f_IMAGE_COLOR_DEPTH_4444
            Me.f_color = OpenGLFeatureFactory.getInstance().f_IMAGE_COLOR_DEPTH_4444
            Me.f_versionSelector = OpenGLFeatureFactory.getInstance().f_OPENGL_AUTO_SELECT
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLConfiguration
        If JR.same(OpenGLConfiguration.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            OpenGLConfiguration.f_instance = New OpenGLConfiguration()
        End If
        Return CType(OpenGLConfiguration.f_instance, OpenGLConfiguration)
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLConfiguration()
        End Sub
    

        Public Overridable Overloads Sub write()
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim features_ As Features = Features.getInstance()
        If ChangedGameFeatureListener.getInstance().isChangedFeature(MainFeatureFactory.getInstance().f_STATIC) Then
            If Me.isOpenGL() Then
                If Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)) Then
                    Me.f_logUtil.putF("Turning on OpenGL", Me, Me.f_commonStrings.f_INIT)
                    features_.addDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)
                    Me.f_logUtil.putF("Using OpenGL Type Feature: " & JR.str(Me.[getType]()), Me, Me.f_commonStrings.f_INIT)
                    features_.addDefault(Me.[getType]())
                    Me.f_logUtil.putF("Using OpenGL ImageColor Feature: " & JR.str(Me.getImageColor()), Me, Me.f_commonStrings.f_INIT)
                    features_.addDefault(Me.getImageColor())
                    Me.f_logUtil.putF("Using OpenGL Color Feature: " & JR.str(Me.getColor()), Me, Me.f_commonStrings.f_INIT)
                    features_.addDefault(Me.getColor())
                    Me.f_logUtil.putF("Using OpenGL Version Selector Feature: " & JR.str(Me.getVersionSelector()), Me, Me.f_commonStrings.f_INIT)
                    features_.addDefault(Me.getVersionSelector())
                End If
            Else
                Me.f_logUtil.putF("OpenGL is Off", Me, Me.f_commonStrings.f_INIT)
            End If
        Else
            If Me.isOpenGL() AndAlso (Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL))) Then
                PreLogUtil.put("OpenGL is set but not Enabled since Statics where not cleared (Reboot or Complete exit is Required)", Me, Me.f_commonStrings.f_INIT)
            End If
        End If
        PreLogUtil.put(JR.toString(Me), Me, Me.f_commonStrings.f_INIT)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gameFeature As Feature, ByVal colorLocked As Boolean)
        Dim features_ As Features = Features.getInstance()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        Dim modified As Boolean = False
        If JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL) Then
            If features_.isFeature(gameFeature) Then
                If Not (Me.isOpenGL()) Then
                    Me.setOpenGL(True)
                    modified = True
                End If
            Else
                If Me.isOpenGL() Then
                    Me.setOpenGL(False)
                    modified = True
                End If
            End If
        End If
        If (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS)) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD)) Then
            If features_.isFeature(gameFeature) Then
                If Not JR.same(gameFeature, Me.[getType]()) Then
                    Me.setType(CType(gameFeature, OpenGLFeature))
                    modified = True
                End If
            End If
        End If
        If ((JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444)) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_565))) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_8888)) Then
            If features_.isFeature(gameFeature) Then
                If Not JR.same(Me.getImageColor(), gameFeature) Then
                    Me.setImageColor(CType(gameFeature, OpenGLFeature))
                    If colorLocked Then
                        If JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444) Then
                            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_4444)
                        ElseIf JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_565) Then
                            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_565)
                        ElseIf JR.same(gameFeature, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_8888) Then
                            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_8888)
                        End If
                    End If
                    modified = True
                End If
            End If
        End If
        If ((JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_4444)) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_565))) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_8888)) Then
            If features_.isFeature(gameFeature) Then
                If Not JR.same(Me.getColor(), gameFeature) Then
                    Me.setColor(CType(gameFeature, OpenGLFeature))
                    modified = True
                End If
            End If
        End If
        If (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_AUTO_SELECT)) OrElse (JR.same(gameFeature, openGLFeatureFactory_.f_OPENGL_MINIMUM)) Then
            If features_.isFeature(gameFeature) Then
                Me.setVersionSelector(CType(gameFeature, OpenGLFeature))
            End If
            modified = True
        End If
        End Sub
    

        Public Overridable Overloads Sub setOpenGL(ByVal opengl As Boolean)
        Me.f_opengl = opengl
        End Sub
    

        Public Overridable Overloads Function isOpenGL() As Boolean
        Return Me.f_opengl
        End Function
    

        Public Overridable Overloads Sub setImageColor(ByVal imageColor As OpenGLFeature)
        Me.f_imageColor = imageColor
        End Sub
    

        Public Overridable Overloads Function getImageColor() As OpenGLFeature
        Return Me.f_imageColor
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color As OpenGLFeature)
        Me.f_color = color
        End Sub
    

        Public Overridable Overloads Function getColor() As OpenGLFeature
        Return Me.f_color
        End Function
    

        Public Overridable Overloads Sub setVersionSelector(ByVal versionSelector As OpenGLFeature)
        Me.f_versionSelector = versionSelector
        End Sub
    

        Public Overridable Overloads Function getVersionSelector() As OpenGLFeature
        Return Me.f_versionSelector
        End Function
    

        Public Overridable Overloads Sub setType(ByVal type As OpenGLFeature)
        Me.f_type = type
        End Sub
    

        Public Overridable Overloads Function [getType]() As OpenGLFeature
        Return Me.f_type
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        stringBuffer.append(" isOpenGL: ")
        stringBuffer.appendboolean(Me.isOpenGL())
        stringBuffer.append(" VersionSelector: ")
        stringBuffer.append(stringUtil_.toString(Me.getVersionSelector()))
        stringBuffer.append(" Type: ")
        stringBuffer.append(stringUtil_.toString(Me.[getType]()))
        stringBuffer.append(" Image Color: ")
        stringBuffer.append(stringUtil_.toString(Me.getImageColor()))
        stringBuffer.append(" Color: ")
        stringBuffer.append(stringUtil_.toString(Me.getColor()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

