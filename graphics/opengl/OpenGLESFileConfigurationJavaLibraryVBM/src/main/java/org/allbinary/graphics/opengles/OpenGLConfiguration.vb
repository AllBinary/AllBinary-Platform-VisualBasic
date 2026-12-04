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
        Public f_FILE As String
        Public f_commonStrings As CommonStrings
        Public f_tsUtil As TsUtil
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
            Me.f_FILE = "OpenGLConfiguration.dat"
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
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
        Try
            If FileFactory.getInstance().isFile(Me.f_FILE) Then
                Me.read()
            Else
                Me.write()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub read()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
        Dim fileInputStream As InputStream = fileInputStreamFactory.getFileInputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
        Dim dataInputStream_ As DataInputStream = New DataInputStream(fileInputStream)
        Dim openGLValue As Integer = dataInputStream_.readInt()
        If openGLValue = 0 Then
            Me.setOpenGL(False)
        ElseIf openGLValue = 1 Then
            Me.setOpenGL(True)
        Else
            Throw JR.toThrow(New JException("Invalid OpenGL Setting"))
        End If
        Dim version As String = dataInputStream_.readUTF()
        If Me.f_tsUtil.compareTo(version, openGLFeatureFactory_.f_OPENGL_AUTO_SELECT.getName()) = 0 Then
            Me.setVersionSelector(openGLFeatureFactory_.f_OPENGL_AUTO_SELECT)
        ElseIf Me.f_tsUtil.compareTo(version, openGLFeatureFactory_.f_OPENGL_MINIMUM.getName()) = 0 Then
            Me.setVersionSelector(openGLFeatureFactory_.f_OPENGL_MINIMUM)
        Else
            Throw JR.toThrow(New JException("OpenGLConfiguration: Error reading version selector: " & JR.str(version)))
        End If
        Dim type As String = dataInputStream_.readUTF()
        If Me.f_tsUtil.compareTo(type, openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD.getName()) = 0 Then
            Me.setType(openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD)
        ElseIf Me.f_tsUtil.compareTo(type, openGLFeatureFactory_.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS.getName()) = 0 Then
            Me.setType(openGLFeatureFactory_.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS)
        Else
            Throw JR.toThrow(New JException("OpenGLConfiguration: Error reading image color"))
        End If
        Dim imageColor As String = dataInputStream_.readUTF()
        If Me.f_tsUtil.compareTo(imageColor, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444.getName()) = 0 Then
            Me.setImageColor(openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444)
        ElseIf Me.f_tsUtil.compareTo(imageColor, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444.getName()) = 0 Then
            Me.setImageColor(openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444)
        ElseIf Me.f_tsUtil.compareTo(imageColor, openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444.getName()) = 0 Then
            Me.setImageColor(openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444)
        Else
            Throw JR.toThrow(New JException("OpenGLConfiguration: Error reading image color: " & JR.str(imageColor)))
        End If
        Dim color As String = dataInputStream_.readUTF()
        If Me.f_tsUtil.compareTo(color, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_4444.getName()) = 0 Then
            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_4444)
        ElseIf Me.f_tsUtil.compareTo(color, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_565.getName()) = 0 Then
            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_565)
        ElseIf Me.f_tsUtil.compareTo(color, openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_8888.getName()) = 0 Then
            Me.setColor(openGLFeatureFactory_.f_OPENGL_COLOR_DEPTH_8888)
        Else
            Throw JR.toThrow(New JException("OpenGLConfiguration: Error reading color: " & JR.str(color)))
        End If
        PreLogUtil.put("Read Configuration: " & JR.str(JR.toString(Me)), Me, "read")
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim closeable_ As Closeable = NullCloseable.f_NULL_CLOSEABLE
        Try
            PreLogUtil.put("Write Configuration: " & JR.str(JR.toString(Me)), Me, "write")
            Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
            Dim fileOutputStream As OutputStream = fileInputStreamFactory.getFileOutputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
            Dim dataOutputStream_ As AbDataOutputStream = New AbDataOutputStream(fileOutputStream)
            closeable_ = dataOutputStream_
            If Me.isOpenGL() Then
                dataOutputStream_.writeInt(1)
            Else
                dataOutputStream_.writeInt(0)
            End If
            dataOutputStream_.writeUTF(Me.getVersionSelector().getName())
            dataOutputStream_.writeUTF(Me.[getType]().getName())
            dataOutputStream_.writeUTF(Me.getImageColor().getName())
            dataOutputStream_.writeUTF(Me.getColor().getName())
            dataOutputStream_.flush()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(closeable_)
        End Try
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim features_ As Features = Features.getInstance()
        If ChangedGameFeatureListener.getInstance().isChangedFeature(MainFeatureFactory.getInstance().f_STATIC) Then
            Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            If Me.isOpenGL() Then
                If (features_.isFeature(openGLFeatureFactory_.f_OPENGL_2D) OrElse features_.isFeature(openGLFeatureFactory_.f_OPENGL_3D)) OrElse features_.isFeature(openGLFeatureFactory_.f_OPENGL_2D_AND_3D) Then
                    If Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)) Then
                        Me.f_logUtil.putF("Turning on OpenGL as Default", Me, Me.f_commonStrings.f_INIT)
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
                    Me.f_logUtil.putF("OpenGL is enabled, but this game does not support OpenGL (Probably from installing with the same package name from a game that had OpenGL available)", Me, Me.f_commonStrings.f_INIT)
                End If
            Else
                Me.f_logUtil.putF("OpenGL is Off", Me, Me.f_commonStrings.f_INIT)
            End If
        Else
            If Me.isOpenGL() AndAlso (Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL))) Then
                PreLogUtil.put("OpenGL is set but not Enabled since statics where not cleared (Reboot or Complete exit is Required)", Me, Me.f_commonStrings.f_INIT)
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
        If modified Then
            Me.write()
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

