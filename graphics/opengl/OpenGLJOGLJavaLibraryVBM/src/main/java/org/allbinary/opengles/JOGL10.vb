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

    Public Class JOGL10
        Implements GL10
        Public f_RED As String
        Public f_GREEN As String
        Public f_BLUE As String
        Public f_ALPHA As String
        Public f_PNAME As String
        Public f__PNAME As String
        Public f_PARAM As String
        Public f_PARAMS As String
        Public f_LIGHT As String
        Public f_FACE As String
        Public f_TARGET As String
        Public f_gl10 As GL2
        Public f_glu As GLU
        Public f_GL_LINE As Integer
        Public f_GL_QUAD_STRIP As Integer

        Private Sub jfields_JOGL10()
            Me.f_RED = "red: "
            Me.f_GREEN = " green: "
            Me.f_BLUE = " blue: "
            Me.f_ALPHA = " alpha: "
            Me.f_PNAME = "pname: "
            Me.f__PNAME = " pname: "
            Me.f_PARAM = " param: "
            Me.f_PARAMS = " params: "
            Me.f_LIGHT = "light: "
            Me.f_FACE = "face: "
            Me.f_TARGET = "target: "
        End Sub
    

        Public Sub New(ByVal gl_ As GL, ByVal gl2 As GL2)
            Me.jfields_JOGL10()
        Me.f_gl10 = gl2
        Me.f_glu = GLU.createGLU(Me.f_gl10)
        Me.f_GL_LINE = GL2.f_GL_LINE
        Me.f_GL_QUAD_STRIP = GL2.f_GL_QUAD_STRIP
        End Sub
    

        Public Overridable Overloads Function getJOGLGL() As GL2
        Return Me.f_gl10
        End Function
    

        Public Overridable Overloads Sub glActiveTexture(ByVal texture As Integer)
        Me.f_gl10.glActiveTexture(texture)
        End Sub
    

        Public Overridable Overloads Sub glAlphaFunc(ByVal func As Integer, ByVal ref As Single)
        Me.f_gl10.glAlphaFunc(func, ref)
        End Sub
    

        Public Overridable Overloads Sub glBindTexture(ByVal target As Integer, ByVal texture As Integer)
        Me.f_gl10.glBindTexture(target, texture)
        End Sub
    

        Public Overridable Overloads Sub glBlendFunc(ByVal sfactor As Integer, ByVal dfactor As Integer)
        Me.f_gl10.glBlendFunc(sfactor, dfactor)
        End Sub
    

        Public Overridable Overloads Sub glClear(ByVal mask As Integer)
        Me.f_gl10.glClear(mask)
        End Sub
    

        Public Overridable Overloads Sub glClearColor(ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        Me.f_gl10.glClearColor(red, green, blue, alpha)
        End Sub
    

        Public Overridable Overloads Sub glClearDepthf(ByVal depth As Single)
        Me.f_gl10.glClearDepthf(depth)
        End Sub
    

        Public Overridable Overloads Sub glClearStencil(ByVal s As Integer)
        Me.f_gl10.glClearStencil(s)
        End Sub
    

        Public Overridable Overloads Sub glClientActiveTexture(ByVal texture As Integer)
        Me.f_gl10.glClientActiveTexture(texture)
        End Sub
    

        Public Overridable Overloads Sub glColor4f(ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        Me.f_gl10.glColor4f(red, green, blue, alpha)
        End Sub
    

        Public Overridable Overloads Sub glColorMask(ByVal red As Boolean, ByVal green As Boolean, ByVal blue As Boolean, ByVal alpha As Boolean)
        Me.f_gl10.glColorMask(red, green, blue, alpha)
        End Sub
    

        Public Overridable Overloads Sub glColorPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Me.f_gl10.glColorPointer(size, type, stride, pointer)
        End Sub
    

        Public Overridable Overloads Sub glCompressedTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer, ByVal imageSize As Integer, ByVal data As Buffer)
        Me.f_gl10.glCompressedTexImage2D(target, level, internalformat, width, height, border, imageSize, data)
        End Sub
    

        Public Overridable Overloads Sub glCompressedTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal imageSize As Integer, ByVal data As Buffer)
        Me.f_gl10.glCompressedTexSubImage2D(target, level, xoffset, yoffset, width, height, format, imageSize, data)
        End Sub
    

        Public Overridable Overloads Sub glCopyTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer)
        Me.f_gl10.glCopyTexImage2D(target, level, internalformat, x, y, width, height, border)
        End Sub
    

        Public Overridable Overloads Sub glCopyTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_gl10.glCopyTexSubImage2D(target, level, xoffset, yoffset, x, y, width, height)
        End Sub
    

        Public Overridable Overloads Sub glCullFace(ByVal mode As Integer)
        Me.f_gl10.glCullFace(mode)
        End Sub
    

        Public Overridable Overloads Sub glDeleteTextures(ByVal n As Integer, ByVal textures As Integer(), ByVal offset As Integer)
        Me.f_gl10.glDeleteTextures(n, textures, offset)
        End Sub
    

        Public Overridable Overloads Sub glDeleteTextures(ByVal n As Integer, ByVal textures As IntBuffer)
        Me.f_gl10.glDeleteTextures(n, textures)
        End Sub
    

        Public Overridable Overloads Sub glDepthFunc(ByVal func As Integer)
        Me.f_gl10.glDepthFunc(func)
        End Sub
    

        Public Overridable Overloads Sub glDepthMask(ByVal flag As Boolean)
        Me.f_gl10.glDepthMask(flag)
        End Sub
    

        Public Overridable Overloads Sub glDepthRangef(ByVal zNear As Single, ByVal zFar As Single)
        Me.f_gl10.glDepthRangef(zNear, zFar)
        End Sub
    

        Public Overridable Overloads Sub glDisable(ByVal cap As Integer)
        Me.f_gl10.glDisable(cap)
        End Sub
    

        Public Overridable Overloads Sub glDisableClientState(ByVal array As Integer)
        Me.f_gl10.glDisableClientState(array)
        End Sub
    

        Public Overridable Overloads Sub glDrawArrays(ByVal mode As Integer, ByVal first As Integer, ByVal count As Integer)
        Me.f_gl10.glDrawArrays(mode, first, count)
        End Sub
    

        Public Overridable Overloads Sub glDrawElements(ByVal mode As Integer, ByVal count As Integer, ByVal type As Integer, ByVal indices As Buffer)
        Me.f_gl10.glDrawElements(mode, count, type, indices)
        End Sub
    

        Public Overridable Overloads Sub glEnable(ByVal cap As Integer)
        Me.f_gl10.glEnable(cap)
        End Sub
    

        Public Overridable Overloads Sub glEnableClientState(ByVal array As Integer)
        Me.f_gl10.glEnableClientState(array)
        End Sub
    

        Public Overridable Overloads Sub glFinish()
        Me.f_gl10.glFinish()
        End Sub
    

        Public Overridable Overloads Sub glFlush()
        Me.f_gl10.glFlush()
        End Sub
    

        Public Overridable Overloads Sub glFogf(ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glFogf(pname, param)
        End Sub
    

        Public Overridable Overloads Sub glFogfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl10.glFogfv(pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glFogfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl10.glFogfv(pname, params)
        End Sub
    

        Public Overridable Overloads Sub glFrontFace(ByVal mode As Integer)
        Me.f_gl10.glFrontFace(mode)
        End Sub
    

        Public Overridable Overloads Sub glFrustumf(ByVal left As Single, ByVal right As Single, ByVal bottom As Single, ByVal top As Single, ByVal zNear As Single, ByVal zFar As Single)
        Me.f_gl10.glFrustumf(left, right, bottom, top, zNear, zFar)
        End Sub
    

        Public Overridable Overloads Sub glGenTextures(ByVal n As Integer, ByVal textures As Integer(), ByVal offset As Integer)
        Me.f_gl10.glGenTextures(n, textures, offset)
        End Sub
    

        Public Overridable Overloads Sub glGenTextures(ByVal n As Integer, ByVal textures As IntBuffer)
        Me.f_gl10.glGenTextures(n, textures)
        End Sub
    

        Public Overridable Overloads Function glGetError() As Integer
        Return Me.f_gl10.glGetError()
        End Function
    

        Public Overridable Overloads Sub glGetIntegerv(ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl10.glGetIntegerv(pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetIntegerv(ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl10.glGetIntegerv(pname, params)
        End Sub
    

        Public Overridable Overloads Function glGetString(ByVal name As Integer) As String
        Return Me.f_gl10.glGetString(name)
        End Function
    

        Public Overridable Overloads Sub glHint(ByVal target As Integer, ByVal mode As Integer)
        Me.f_gl10.glHint(target, mode)
        End Sub
    

        Public Overridable Overloads Sub glLightModelf(ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glLightModelf(pname, param)
        End Sub
    

        Public Overridable Overloads Sub glLightModelfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl10.glLightModelfv(pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glLightModelfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl10.glLightModelfv(pname, params)
        End Sub
    

        Public Overridable Overloads Sub glLightf(ByVal light As Integer, ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glLightf(light, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl10.glLightfv(light, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl10.glLightfv(light, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glLineWidth(ByVal width As Single)
        Me.f_gl10.glLineWidth(width)
        End Sub
    

        Public Overridable Overloads Sub glLoadIdentity()
        Me.f_gl10.glLoadIdentity()
        End Sub
    

        Public Overridable Overloads Sub glLoadMatrixf(ByVal m As Single(), ByVal offset As Integer)
        Me.f_gl10.glLoadMatrixf(m, offset)
        End Sub
    

        Public Overridable Overloads Sub glLoadMatrixf(ByVal m As FloatBuffer)
        Me.f_gl10.glLoadMatrixf(m)
        End Sub
    

        Public Overridable Overloads Sub glLogicOp(ByVal opcode As Integer)
        Me.f_gl10.glLogicOp(opcode)
        End Sub
    

        Public Overridable Overloads Sub glMaterialf(ByVal face As Integer, ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glMaterialf(face, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl10.glMaterialfv(face, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl10.glMaterialfv(face, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glMatrixMode(ByVal mode As Integer)
        Me.f_gl10.glMatrixMode(mode)
        End Sub
    

        Public Overridable Overloads Sub glMultMatrixf(ByVal m As Single(), ByVal offset As Integer)
        Me.f_gl10.glMultMatrixf(m, offset)
        End Sub
    

        Public Overridable Overloads Sub glMultMatrixf(ByVal m As FloatBuffer)
        Me.f_gl10.glMultMatrixf(m)
        End Sub
    

        Public Overridable Overloads Sub glMultiTexCoord4f(ByVal target As Integer, ByVal s As Single, ByVal t As Single, ByVal r As Single, ByVal q As Single)
        Me.f_gl10.glMultiTexCoord4f(target, s, t, r, q)
        End Sub
    

        Public Overridable Overloads Sub glNormal3f(ByVal nx As Single, ByVal ny As Single, ByVal nz As Single)
        Me.f_gl10.glNormal3f(nx, ny, nz)
        End Sub
    

        Public Overridable Overloads Sub glNormalPointer(ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Me.f_gl10.glNormalPointer(type, stride, pointer)
        End Sub
    

        Public Overridable Overloads Sub glOrthof(ByVal left As Single, ByVal right As Single, ByVal bottom As Single, ByVal top As Single, ByVal zNear As Single, ByVal zFar As Single)
        Me.f_gl10.glOrthof(left, right, bottom, top, zNear, zFar)
        End Sub
    

        Public Overridable Overloads Sub glPixelStorei(ByVal pname As Integer, ByVal param As Integer)
        Me.f_gl10.glPixelStorei(pname, param)
        End Sub
    

        Public Overridable Overloads Sub glPointSize(ByVal size As Single)
        Me.f_gl10.glPointSize(size)
        End Sub
    

        Public Overridable Overloads Sub glPolygonOffset(ByVal factor As Single, ByVal units As Single)
        Me.f_gl10.glPolygonOffset(factor, units)
        End Sub
    

        Public Overridable Overloads Sub glPopMatrix()
        Me.f_gl10.glPopMatrix()
        End Sub
    

        Public Overridable Overloads Sub glPushMatrix()
        Me.f_gl10.glPushMatrix()
        End Sub
    

        Public Overridable Overloads Sub glReadPixels(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Me.f_gl10.glReadPixels(x, y, width, height, format, type, pixels)
        End Sub
    

        Public Overridable Overloads Sub glRotatef(ByVal angle As Single, ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Me.f_gl10.glRotatef(angle, x, y, z)
        End Sub
    

        Public Overridable Overloads Sub glRotatex(ByVal angle As Integer, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_gl10.glRotatef(angle, x, y, z)
        End Sub
    

        Public Overridable Overloads Sub glSampleCoverage(ByVal value As Single, ByVal invert As Boolean)
        Me.f_gl10.glSampleCoverage(value, invert)
        End Sub
    

        Public Overridable Overloads Sub glScalef(ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Me.f_gl10.glScalef(x, y, z)
        End Sub
    

        Public Overridable Overloads Sub glScalex(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_gl10.glScalef(x, y, z)
        End Sub
    

        Public Overridable Overloads Sub glScissor(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_gl10.glScissor(x, y, width, height)
        End Sub
    

        Public Overridable Overloads Sub glShadeModel(ByVal mode As Integer)
        Me.f_gl10.glShadeModel(mode)
        End Sub
    

        Public Overridable Overloads Sub glStencilFunc(ByVal func As Integer, ByVal ref As Integer, ByVal mask As Integer)
        Me.f_gl10.glStencilFunc(func, ref, mask)
        End Sub
    

        Public Overridable Overloads Sub glStencilMask(ByVal mask As Integer)
        Me.f_gl10.glStencilMask(mask)
        End Sub
    

        Public Overridable Overloads Sub glStencilOp(ByVal fail As Integer, ByVal zfail As Integer, ByVal zpass As Integer)
        Me.f_gl10.glStencilOp(fail, zfail, zpass)
        End Sub
    

        Public Overridable Overloads Sub glTexCoordPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Me.f_gl10.glTexCoordPointer(size, type, stride, pointer)
        End Sub
    

        Public Overridable Overloads Sub glTexEnvf(ByVal target As Integer, ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glTexEnvf(target, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glTexEnvfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl10.glTexEnvfv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glTexEnvfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl10.glTexEnvfv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Me.f_gl10.glTexImage2D(target, level, internalformat, width, height, border, format, type, pixels)
        End Sub
    

        Public Overridable Overloads Sub glTexParameterf(ByVal target As Integer, ByVal pname As Integer, ByVal param As Single)
        Me.f_gl10.glTexParameterf(target, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glTexParameteri(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Me.f_gl10.glTexParameteri(target, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Me.f_gl10.glTexSubImage2D(target, level, xoffset, yoffset, width, height, format, type, pixels)
        End Sub
    

        Public Overridable Overloads Sub glTranslatef(ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Me.f_gl10.glTranslatef(x, y, z)
        End Sub
    

        Public Overridable Overloads Sub glVertexPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Me.f_gl10.glVertexPointer(size, type, stride, pointer)
        End Sub
    

        Public Overridable Overloads Sub glViewport(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_gl10.glViewport(x, y, width, height)
        End Sub
    

        Public Overridable Overloads Sub glBegin(ByVal i As Integer)
        Me.f_gl10.glBegin(i)
        End Sub
    

        Public Overridable Overloads Sub glEnd()
        Me.f_gl10.glEnd()
        End Sub
    

        Public Overridable Overloads Sub glVertex3f(ByVal f As Single, ByVal f2 As Single, ByVal f3 As Single)
        Me.f_gl10.glVertex3f(f, f2, f3)
        End Sub
    

        Public Overridable Overloads Sub glPolygonMode(ByVal i As Integer, ByVal i1 As Integer)
        Me.f_gl10.glPolygonMode(i, i1)
        End Sub

        Private Sub jimpl_GL10_glActiveTexture_1(ByVal jp0 As Integer) Implements GL10.glActiveTexture
            Me.glActiveTexture(jp0)
        End Sub

        Private Sub jimpl_GL10_glAlphaFunc_2(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glAlphaFunc
            Me.glAlphaFunc(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glBindTexture_3(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBindTexture
            Me.glBindTexture(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glBlendFunc_4(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBlendFunc
            Me.glBlendFunc(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glClear_5(ByVal jp0 As Integer) Implements GL10.glClear
            Me.glClear(jp0)
        End Sub

        Private Sub jimpl_GL10_glClearColor_6(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glClearColor
            Me.glClearColor(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glClearDepthf_7(ByVal jp0 As Single) Implements GL10.glClearDepthf
            Me.glClearDepthf(jp0)
        End Sub

        Private Sub jimpl_GL10_glClearStencil_8(ByVal jp0 As Integer) Implements GL10.glClearStencil
            Me.glClearStencil(jp0)
        End Sub

        Private Sub jimpl_GL10_glClientActiveTexture_9(ByVal jp0 As Integer) Implements GL10.glClientActiveTexture
            Me.glClientActiveTexture(jp0)
        End Sub

        Private Sub jimpl_GL10_glColor4f_10(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glColor4f
            Me.glColor4f(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glColorMask_11(ByVal jp0 As Boolean, ByVal jp1 As Boolean, ByVal jp2 As Boolean, ByVal jp3 As Boolean) Implements GL10.glColorMask
            Me.glColorMask(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glColorPointer_12(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glColorPointer
            Me.glColorPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glCompressedTexImage2D_13(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Buffer) Implements GL10.glCompressedTexImage2D
            Me.glCompressedTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCompressedTexSubImage2D_14(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glCompressedTexSubImage2D
            Me.glCompressedTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glCopyTexImage2D_15(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexImage2D
            Me.glCopyTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCopyTexSubImage2D_16(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexSubImage2D
            Me.glCopyTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCullFace_17(ByVal jp0 As Integer) Implements GL10.glCullFace
            Me.glCullFace(jp0)
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_18(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glDeleteTextures
            Me.glDeleteTextures(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_19(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glDeleteTextures
            Me.glDeleteTextures(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glDepthFunc_20(ByVal jp0 As Integer) Implements GL10.glDepthFunc
            Me.glDepthFunc(jp0)
        End Sub

        Private Sub jimpl_GL10_glDepthMask_21(ByVal jp0 As Boolean) Implements GL10.glDepthMask
            Me.glDepthMask(jp0)
        End Sub

        Private Sub jimpl_GL10_glDepthRangef_22(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glDepthRangef
            Me.glDepthRangef(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glDisable_23(ByVal jp0 As Integer) Implements GL10.glDisable
            Me.glDisable(jp0)
        End Sub

        Private Sub jimpl_GL10_glDisableClientState_24(ByVal jp0 As Integer) Implements GL10.glDisableClientState
            Me.glDisableClientState(jp0)
        End Sub

        Private Sub jimpl_GL10_glDrawArrays_25(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glDrawArrays
            Me.glDrawArrays(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glDrawElements_26(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glDrawElements
            Me.glDrawElements(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glEnable_27(ByVal jp0 As Integer) Implements GL10.glEnable
            Me.glEnable(jp0)
        End Sub

        Private Sub jimpl_GL10_glEnableClientState_28(ByVal jp0 As Integer) Implements GL10.glEnableClientState
            Me.glEnableClientState(jp0)
        End Sub

        Private Sub jimpl_GL10_glFinish_29() Implements GL10.glFinish
            Me.glFinish()
        End Sub

        Private Sub jimpl_GL10_glFlush_30() Implements GL10.glFlush
            Me.glFlush()
        End Sub

        Private Sub jimpl_GL10_glFogf_31(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glFogf
            Me.glFogf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glFogfv_32(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glFogfv
            Me.glFogfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glFogfv_33(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glFogfv
            Me.glFogfv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glFrontFace_34(ByVal jp0 As Integer) Implements GL10.glFrontFace
            Me.glFrontFace(jp0)
        End Sub

        Private Sub jimpl_GL10_glFrustumf_35(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glFrustumf
            Me.glFrustumf(jp0, jp1, jp2, jp3, jp4, jp5)
        End Sub

        Private Sub jimpl_GL10_glGenTextures_36(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGenTextures
            Me.glGenTextures(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glGenTextures_37(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGenTextures
            Me.glGenTextures(jp0, jp1)
        End Sub

        Private Function jimpl_GL10_glGetError_38() As Integer Implements GL10.glGetError
            Return Me.glGetError()
        End Function

        Private Sub jimpl_GL10_glGetIntegerv_39(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGetIntegerv
            Me.glGetIntegerv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glGetIntegerv_40(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGetIntegerv
            Me.glGetIntegerv(jp0, jp1)
        End Sub

        Private Function jimpl_GL10_glGetString_41(ByVal jp0 As Integer) As String Implements GL10.glGetString
            Return Me.glGetString(jp0)
        End Function

        Private Sub jimpl_GL10_glHint_42(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glHint
            Me.glHint(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightModelf_43(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glLightModelf
            Me.glLightModelf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_44(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glLightModelfv
            Me.glLightModelfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_45(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glLightModelfv
            Me.glLightModelfv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightf_46(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glLightf
            Me.glLightf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLightfv_47(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glLightfv
            Me.glLightfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glLightfv_48(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glLightfv
            Me.glLightfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLineWidth_49(ByVal jp0 As Single) Implements GL10.glLineWidth
            Me.glLineWidth(jp0)
        End Sub

        Private Sub jimpl_GL10_glLoadIdentity_50() Implements GL10.glLoadIdentity
            Me.glLoadIdentity()
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_51(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glLoadMatrixf
            Me.glLoadMatrixf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_52(ByVal jp0 As FloatBuffer) Implements GL10.glLoadMatrixf
            Me.glLoadMatrixf(jp0)
        End Sub

        Private Sub jimpl_GL10_glLogicOp_53(ByVal jp0 As Integer) Implements GL10.glLogicOp
            Me.glLogicOp(jp0)
        End Sub

        Private Sub jimpl_GL10_glMaterialf_54(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glMaterialf
            Me.glMaterialf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_55(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glMaterialfv
            Me.glMaterialfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_56(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glMaterialfv
            Me.glMaterialfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glMatrixMode_57(ByVal jp0 As Integer) Implements GL10.glMatrixMode
            Me.glMatrixMode(jp0)
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_58(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glMultMatrixf
            Me.glMultMatrixf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_59(ByVal jp0 As FloatBuffer) Implements GL10.glMultMatrixf
            Me.glMultMatrixf(jp0)
        End Sub

        Private Sub jimpl_GL10_glMultiTexCoord4f_60(ByVal jp0 As Integer, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single) Implements GL10.glMultiTexCoord4f
            Me.glMultiTexCoord4f(jp0, jp1, jp2, jp3, jp4)
        End Sub

        Private Sub jimpl_GL10_glNormal3f_61(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glNormal3f
            Me.glNormal3f(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glNormalPointer_62(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Buffer) Implements GL10.glNormalPointer
            Me.glNormalPointer(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glOrthof_63(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glOrthof
            Me.glOrthof(jp0, jp1, jp2, jp3, jp4, jp5)
        End Sub

        Private Sub jimpl_GL10_glPixelStorei_64(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPixelStorei
            Me.glPixelStorei(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glPointSize_65(ByVal jp0 As Single) Implements GL10.glPointSize
            Me.glPointSize(jp0)
        End Sub

        Private Sub jimpl_GL10_glPolygonOffset_66(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glPolygonOffset
            Me.glPolygonOffset(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glPopMatrix_67() Implements GL10.glPopMatrix
            Me.glPopMatrix()
        End Sub

        Private Sub jimpl_GL10_glPushMatrix_68() Implements GL10.glPushMatrix
            Me.glPushMatrix()
        End Sub

        Private Sub jimpl_GL10_glReadPixels_69(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Buffer) Implements GL10.glReadPixels
            Me.glReadPixels(jp0, jp1, jp2, jp3, jp4, jp5, jp6)
        End Sub

        Private Sub jimpl_GL10_glRotatef_70(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glRotatef
            Me.glRotatef(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glRotatex_71(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glRotatex
            Me.glRotatex(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glSampleCoverage_72(ByVal jp0 As Single, ByVal jp1 As Boolean) Implements GL10.glSampleCoverage
            Me.glSampleCoverage(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glScalef_73(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glScalef
            Me.glScalef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glScalex_74(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glScalex
            Me.glScalex(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glScissor_75(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glScissor
            Me.glScissor(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glShadeModel_76(ByVal jp0 As Integer) Implements GL10.glShadeModel
            Me.glShadeModel(jp0)
        End Sub

        Private Sub jimpl_GL10_glStencilFunc_77(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilFunc
            Me.glStencilFunc(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glStencilMask_78(ByVal jp0 As Integer) Implements GL10.glStencilMask
            Me.glStencilMask(jp0)
        End Sub

        Private Sub jimpl_GL10_glStencilOp_79(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilOp
            Me.glStencilOp(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexCoordPointer_80(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glTexCoordPointer
            Me.glTexCoordPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glTexEnvf_81(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexEnvf
            Me.glTexEnvf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_82(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glTexEnvfv
            Me.glTexEnvfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_83(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glTexEnvfv
            Me.glTexEnvfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexImage2D_84(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexImage2D
            Me.glTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glTexParameterf_85(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexParameterf
            Me.glTexParameterf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexParameteri_86(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTexParameteri
            Me.glTexParameteri(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexSubImage2D_87(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexSubImage2D
            Me.glTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glTranslatef_88(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glTranslatef
            Me.glTranslatef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glVertexPointer_89(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glVertexPointer
            Me.glVertexPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glViewport_90(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glViewport
            Me.glViewport(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glBegin_91(ByVal jp0 As Integer) Implements GL10.glBegin
            Me.glBegin(jp0)
        End Sub

        Private Sub jimpl_GL10_glEnd_92() Implements GL10.glEnd
            Me.glEnd()
        End Sub

        Private Sub jimpl_GL10_glVertex3f_93(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glVertex3f
            Me.glVertex3f(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glPolygonMode_94(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPolygonMode
            Me.glPolygonMode(jp0, jp1)
        End Sub
    End Class

End Namespace

