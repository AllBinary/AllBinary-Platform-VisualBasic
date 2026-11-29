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

    Public Class JOGL11
        Inherits JOGL10
        Implements GL11
        Public f_gl11 As GL2
    

        Public Sub New(ByVal gl As GL)
            Me.New(gl, CType(gl, GL2))
        
        End Sub
    

        Public Sub New(ByVal gl As GL, ByVal gl2 As GL2)
            MyBase.New(gl, gl2)
        
        Me.f_gl11 = Me.getJOGLGL()
        End Sub
    

        Public Overridable Overloads Sub glBindBuffer(ByVal target As Integer, ByVal buffer As Integer)
        Me.f_gl11.glBindBuffer(target, buffer)
        End Sub
    

        Public Overridable Overloads Sub glBufferData(ByVal target As Integer, ByVal size As Integer, ByVal data As Buffer, ByVal usage As Integer)
        Me.f_gl11.glBufferData(target, size, data, usage)
        End Sub
    

        Public Overridable Overloads Sub glBufferSubData(ByVal target As Integer, ByVal offset As Integer, ByVal size As Integer, ByVal data As Buffer)
        Me.f_gl11.glBufferSubData(target, offset, size, data)
        End Sub
    

        Public Overridable Overloads Sub glClipPlanef(ByVal plane As Integer, ByVal equation As Single(), ByVal offset As Integer)
        Me.f_gl11.glClipPlanef(plane, equation, offset)
        End Sub
    

        Public Overridable Overloads Sub glClipPlanef(ByVal plane As Integer, ByVal equation As FloatBuffer)
        Me.f_gl11.glClipPlanef(plane, equation)
        End Sub
    

        Public Overridable Overloads Sub glColor4ub(ByVal red As SByte, ByVal green As SByte, ByVal blue As SByte, ByVal alpha As SByte)
        Me.f_gl11.glColor4ub(red, green, blue, alpha)
        End Sub
    

        Public Overloads Overrides Sub glColorPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Me.f_gl11.glColorPointer(size, type, stride, offset)
        End Sub
    

        Public Overridable Overloads Sub glDeleteBuffers(ByVal n As Integer, ByVal buffers As Integer(), ByVal offset As Integer)
        Me.f_gl11.glDeleteBuffers(n, buffers, offset)
        End Sub
    

        Public Overridable Overloads Sub glDeleteBuffers(ByVal n As Integer, ByVal buffers As IntBuffer)
        Me.f_gl11.glDeleteBuffers(n, buffers)
        End Sub
    

        Public Overloads Overrides Sub glDrawElements(ByVal mode As Integer, ByVal count As Integer, ByVal type As Integer, ByVal offset As Integer)
        Me.f_gl11.glDrawElements(mode, count, type, offset)
        End Sub
    

        Public Overridable Overloads Sub glGenBuffers(ByVal n As Integer, ByVal buffers As Integer(), ByVal offset As Integer)
        Me.f_gl11.glGenBuffers(n, buffers, offset)
        End Sub
    

        Public Overridable Overloads Sub glGenBuffers(ByVal n As Integer, ByVal buffers As IntBuffer)
        Me.f_gl11.glGenBuffers(n, buffers)
        End Sub
    

        Public Overridable Overloads Sub glGetBufferParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glGetBufferParameteriv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetBufferParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl11.glGetBufferParameteriv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetClipPlanef(ByVal pname As Integer, ByVal eqn As Single(), ByVal offset As Integer)
        Me.f_gl11.glGetClipPlanef(pname, eqn, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetClipPlanef(ByVal pname As Integer, ByVal eqn As FloatBuffer)
        Me.f_gl11.glGetClipPlanef(pname, eqn)
        End Sub
    

        Public Overridable Overloads Sub glGetFloatv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glGetFloatv(pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetFloatv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glGetFloatv(pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glGetLightfv(light, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glGetLightfv(light, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glGetMaterialfv(face, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glGetMaterialfv(face, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetTexEnviv(ByVal env As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glGetTexEnviv(env, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetTexEnviv(ByVal env As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl11.glGetTexEnviv(env, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glGetTexParameterfv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glGetTexParameterfv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glGetTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glGetTexParameteriv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glGetTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl11.glGetTexParameteriv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Function glIsBuffer(ByVal buffer As Integer) As Boolean
        Return Me.f_gl11.glIsBuffer(buffer)
        End Function
    

        Public Overridable Overloads Function glIsEnabled(ByVal cap As Integer) As Boolean
        Return Me.f_gl11.glIsEnabled(cap)
        End Function
    

        Public Overridable Overloads Function glIsTexture(ByVal texture As Integer) As Boolean
        Return Me.f_gl11.glIsTexture(texture)
        End Function
    

        Public Overloads Overrides Sub glNormalPointer(ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Me.f_gl11.glNormalPointer(type, stride, offset)
        End Sub
    

        Public Overridable Overloads Sub glPointParameterf(ByVal pname As Integer, ByVal param As Single)
        Me.f_gl11.glPointParameterf(pname, param)
        End Sub
    

        Public Overridable Overloads Sub glPointParameterfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glPointParameterfv(pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glPointParameterfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glPointParameterfv(pname, params)
        End Sub
    

        Public Overloads Overrides Sub glTexCoordPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Me.f_gl11.glTexCoordPointer(size, type, stride, offset)
        End Sub
    

        Public Overridable Overloads Sub glTexEnvi(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Me.f_gl11.glTexEnvi(target, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glTexEnviv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glTexEnviv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glTexEnviv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl11.glTexEnviv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Me.f_gl11.glTexParameterfv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Me.f_gl11.glTexParameterfv(target, pname, params)
        End Sub
    

        Public Overloads Overrides Sub glTexParameteri(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Me.f_gl11.glTexParameteri(target, pname, param)
        End Sub
    

        Public Overridable Overloads Sub glTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glTexParameteriv(target, pname, params, offset)
        End Sub
    

        Public Overridable Overloads Sub glTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Me.f_gl11.glTexParameteriv(target, pname, params)
        End Sub
    

        Public Overridable Overloads Sub glTexParameterxv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Me.f_gl11.glTexParameteriv(target, pname, params, offset)
        End Sub
    

        Public Overloads Overrides Sub glVertexPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Me.f_gl11.glVertexPointer(size, type, stride, offset)
        End Sub

        Private Sub jimpl_GL11_glBindBuffer_1(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL11.glBindBuffer
            Me.glBindBuffer(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glBufferData_2(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Buffer, ByVal jp3 As Integer) Implements GL11.glBufferData
            Me.glBufferData(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glBufferSubData_3(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL11.glBufferSubData
            Me.glBufferSubData(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glClipPlanef_4(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL11.glClipPlanef
            Me.glClipPlanef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glClipPlanef_5(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL11.glClipPlanef
            Me.glClipPlanef(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glColor4ub_6(ByVal jp0 As SByte, ByVal jp1 As SByte, ByVal jp2 As SByte, ByVal jp3 As SByte) Implements GL11.glColor4ub
            Me.glColor4ub(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glColorPointer_7(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL11.glColorPointer
            Me.glColorPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glDeleteBuffers_8(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL11.glDeleteBuffers
            Me.glDeleteBuffers(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glDeleteBuffers_9(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL11.glDeleteBuffers
            Me.glDeleteBuffers(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glDrawElements_10(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL11.glDrawElements
            Me.glDrawElements(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGenBuffers_11(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL11.glGenBuffers
            Me.glGenBuffers(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGenBuffers_12(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL11.glGenBuffers
            Me.glGenBuffers(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glGetBufferParameteriv_13(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL11.glGetBufferParameteriv
            Me.glGetBufferParameteriv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetBufferParameteriv_14(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL11.glGetBufferParameteriv
            Me.glGetBufferParameteriv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetClipPlanef_15(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL11.glGetClipPlanef
            Me.glGetClipPlanef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetClipPlanef_16(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL11.glGetClipPlanef
            Me.glGetClipPlanef(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glGetFloatv_17(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL11.glGetFloatv
            Me.glGetFloatv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetFloatv_18(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL11.glGetFloatv
            Me.glGetFloatv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glGetLightfv_19(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL11.glGetLightfv
            Me.glGetLightfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetLightfv_20(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL11.glGetLightfv
            Me.glGetLightfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetMaterialfv_21(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL11.glGetMaterialfv
            Me.glGetMaterialfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetMaterialfv_22(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL11.glGetMaterialfv
            Me.glGetMaterialfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetTexEnviv_23(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL11.glGetTexEnviv
            Me.glGetTexEnviv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetTexEnviv_24(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL11.glGetTexEnviv
            Me.glGetTexEnviv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetTexParameterfv_25(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL11.glGetTexParameterfv
            Me.glGetTexParameterfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetTexParameterfv_26(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL11.glGetTexParameterfv
            Me.glGetTexParameterfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glGetTexParameteriv_27(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL11.glGetTexParameteriv
            Me.glGetTexParameteriv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glGetTexParameteriv_28(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL11.glGetTexParameteriv
            Me.glGetTexParameteriv(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_GL11_glIsBuffer_29(ByVal jp0 As Integer) As Boolean Implements GL11.glIsBuffer
            Return Me.glIsBuffer(jp0)
        End Function

        Private Function jimpl_GL11_glIsEnabled_30(ByVal jp0 As Integer) As Boolean Implements GL11.glIsEnabled
            Return Me.glIsEnabled(jp0)
        End Function

        Private Function jimpl_GL11_glIsTexture_31(ByVal jp0 As Integer) As Boolean Implements GL11.glIsTexture
            Return Me.glIsTexture(jp0)
        End Function

        Private Sub jimpl_GL11_glNormalPointer_32(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL11.glNormalPointer
            Me.glNormalPointer(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glPointParameterf_33(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL11.glPointParameterf
            Me.glPointParameterf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glPointParameterfv_34(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL11.glPointParameterfv
            Me.glPointParameterfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glPointParameterfv_35(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL11.glPointParameterfv
            Me.glPointParameterfv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL11_glTexCoordPointer_36(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL11.glTexCoordPointer
            Me.glTexCoordPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glTexEnvi_37(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL11.glTexEnvi
            Me.glTexEnvi(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glTexEnviv_38(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL11.glTexEnviv
            Me.glTexEnviv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glTexEnviv_39(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL11.glTexEnviv
            Me.glTexEnviv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glTexParameterfv_40(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL11.glTexParameterfv
            Me.glTexParameterfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glTexParameterfv_41(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL11.glTexParameterfv
            Me.glTexParameterfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glTexParameteri_42(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL11.glTexParameteri
            Me.glTexParameteri(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glTexParameteriv_43(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL11.glTexParameteriv
            Me.glTexParameteriv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL11_glTexParameteriv_44(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL11.glTexParameteriv
            Me.glTexParameteriv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL11_glVertexPointer_45(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL11.glVertexPointer
            Me.glVertexPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glActiveTexture_1(ByVal jp0 As Integer) Implements GL10.glActiveTexture
            Me.glActiveTexture(jp0)
        End Sub

        Private Sub jimpl_GL10_glAlphaFunc_2(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glAlphaFunc
            Me.glAlphaFunc(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glAlphaFuncx_3(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glAlphaFuncx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glBindTexture_4(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBindTexture
            Me.glBindTexture(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glBlendFunc_5(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBlendFunc
            Me.glBlendFunc(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glClear_6(ByVal jp0 As Integer) Implements GL10.glClear
            Me.glClear(jp0)
        End Sub

        Private Sub jimpl_GL10_glClearColor_7(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glClearColor
            Me.glClearColor(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glClearColorx_8(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glClearColorx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClearDepthf_9(ByVal jp0 As Single) Implements GL10.glClearDepthf
            Me.glClearDepthf(jp0)
        End Sub

        Private Sub jimpl_GL10_glClearDepthx_10(ByVal jp0 As Integer) Implements GL10.glClearDepthx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClearStencil_11(ByVal jp0 As Integer) Implements GL10.glClearStencil
            Me.glClearStencil(jp0)
        End Sub

        Private Sub jimpl_GL10_glClientActiveTexture_12(ByVal jp0 As Integer) Implements GL10.glClientActiveTexture
            Me.glClientActiveTexture(jp0)
        End Sub

        Private Sub jimpl_GL10_glColor4f_13(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glColor4f
            Me.glColor4f(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glColor4x_14(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glColor4x
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glColorMask_15(ByVal jp0 As Boolean, ByVal jp1 As Boolean, ByVal jp2 As Boolean, ByVal jp3 As Boolean) Implements GL10.glColorMask
            Me.glColorMask(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glColorPointer_16(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glColorPointer
            Me.glColorPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glCompressedTexImage2D_17(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Buffer) Implements GL10.glCompressedTexImage2D
            Me.glCompressedTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCompressedTexSubImage2D_18(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glCompressedTexSubImage2D
            Me.glCompressedTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glCopyTexImage2D_19(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexImage2D
            Me.glCopyTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCopyTexSubImage2D_20(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexSubImage2D
            Me.glCopyTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7)
        End Sub

        Private Sub jimpl_GL10_glCullFace_21(ByVal jp0 As Integer) Implements GL10.glCullFace
            Me.glCullFace(jp0)
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_22(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glDeleteTextures
            Me.glDeleteTextures(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_23(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glDeleteTextures
            Me.glDeleteTextures(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glDepthFunc_24(ByVal jp0 As Integer) Implements GL10.glDepthFunc
            Me.glDepthFunc(jp0)
        End Sub

        Private Sub jimpl_GL10_glDepthMask_25(ByVal jp0 As Boolean) Implements GL10.glDepthMask
            Me.glDepthMask(jp0)
        End Sub

        Private Sub jimpl_GL10_glDepthRangef_26(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glDepthRangef
            Me.glDepthRangef(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glDepthRangex_27(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glDepthRangex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDisable_28(ByVal jp0 As Integer) Implements GL10.glDisable
            Me.glDisable(jp0)
        End Sub

        Private Sub jimpl_GL10_glDisableClientState_29(ByVal jp0 As Integer) Implements GL10.glDisableClientState
            Me.glDisableClientState(jp0)
        End Sub

        Private Sub jimpl_GL10_glDrawArrays_30(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glDrawArrays
            Me.glDrawArrays(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glDrawElements_31(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glDrawElements
            Me.glDrawElements(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glEnable_32(ByVal jp0 As Integer) Implements GL10.glEnable
            Me.glEnable(jp0)
        End Sub

        Private Sub jimpl_GL10_glEnableClientState_33(ByVal jp0 As Integer) Implements GL10.glEnableClientState
            Me.glEnableClientState(jp0)
        End Sub

        Private Sub jimpl_GL10_glFinish_34() Implements GL10.glFinish
            Me.glFinish()
        End Sub

        Private Sub jimpl_GL10_glFlush_35() Implements GL10.glFlush
            Me.glFlush()
        End Sub

        Private Sub jimpl_GL10_glFogf_36(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glFogf
            Me.glFogf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glFogfv_37(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glFogfv
            Me.glFogfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glFogfv_38(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glFogfv
            Me.glFogfv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glFogx_39(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glFogx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFogxv_40(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glFogxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFogxv_41(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glFogxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFrontFace_42(ByVal jp0 As Integer) Implements GL10.glFrontFace
            Me.glFrontFace(jp0)
        End Sub

        Private Sub jimpl_GL10_glFrustumf_43(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glFrustumf
            Me.glFrustumf(jp0, jp1, jp2, jp3, jp4, jp5)
        End Sub

        Private Sub jimpl_GL10_glFrustumx_44(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer) Implements GL10.glFrustumx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glGenTextures_45(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGenTextures
            Me.glGenTextures(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glGenTextures_46(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGenTextures
            Me.glGenTextures(jp0, jp1)
        End Sub

        Private Function jimpl_GL10_glGetError_47() As Integer Implements GL10.glGetError
            Return Me.glGetError()
        End Function

        Private Sub jimpl_GL10_glGetIntegerv_48(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGetIntegerv
            Me.glGetIntegerv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glGetIntegerv_49(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGetIntegerv
            Me.glGetIntegerv(jp0, jp1)
        End Sub

        Private Function jimpl_GL10_glGetString_50(ByVal jp0 As Integer) As String Implements GL10.glGetString
            Return Me.glGetString(jp0)
        End Function

        Private Sub jimpl_GL10_glHint_51(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glHint
            Me.glHint(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightModelf_52(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glLightModelf
            Me.glLightModelf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_53(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glLightModelfv
            Me.glLightModelfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_54(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glLightModelfv
            Me.glLightModelfv(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLightModelx_55(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glLightModelx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightModelxv_56(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glLightModelxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightModelxv_57(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glLightModelxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightf_58(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glLightf
            Me.glLightf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLightfv_59(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glLightfv
            Me.glLightfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glLightfv_60(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glLightfv
            Me.glLightfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glLightx_61(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glLightx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightxv_62(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL10.glLightxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightxv_63(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL10.glLightxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLineWidth_64(ByVal jp0 As Single) Implements GL10.glLineWidth
            Me.glLineWidth(jp0)
        End Sub

        Private Sub jimpl_GL10_glLineWidthx_65(ByVal jp0 As Integer) Implements GL10.glLineWidthx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLoadIdentity_66() Implements GL10.glLoadIdentity
            Me.glLoadIdentity()
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_67(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glLoadMatrixf
            Me.glLoadMatrixf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_68(ByVal jp0 As FloatBuffer) Implements GL10.glLoadMatrixf
            Me.glLoadMatrixf(jp0)
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixx_69(ByVal jp0 As Integer(), ByVal jp1 As Integer) Implements GL10.glLoadMatrixx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixx_70(ByVal jp0 As IntBuffer) Implements GL10.glLoadMatrixx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLogicOp_71(ByVal jp0 As Integer) Implements GL10.glLogicOp
            Me.glLogicOp(jp0)
        End Sub

        Private Sub jimpl_GL10_glMaterialf_72(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glMaterialf
            Me.glMaterialf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_73(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glMaterialfv
            Me.glMaterialfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_74(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glMaterialfv
            Me.glMaterialfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glMaterialx_75(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glMaterialx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMaterialxv_76(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL10.glMaterialxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMaterialxv_77(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL10.glMaterialxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMatrixMode_78(ByVal jp0 As Integer) Implements GL10.glMatrixMode
            Me.glMatrixMode(jp0)
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_79(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glMultMatrixf
            Me.glMultMatrixf(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_80(ByVal jp0 As FloatBuffer) Implements GL10.glMultMatrixf
            Me.glMultMatrixf(jp0)
        End Sub

        Private Sub jimpl_GL10_glMultMatrixx_81(ByVal jp0 As Integer(), ByVal jp1 As Integer) Implements GL10.glMultMatrixx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMultMatrixx_82(ByVal jp0 As IntBuffer) Implements GL10.glMultMatrixx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMultiTexCoord4f_83(ByVal jp0 As Integer, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single) Implements GL10.glMultiTexCoord4f
            Me.glMultiTexCoord4f(jp0, jp1, jp2, jp3, jp4)
        End Sub

        Private Sub jimpl_GL10_glMultiTexCoord4x_84(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer) Implements GL10.glMultiTexCoord4x
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glNormal3f_85(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glNormal3f
            Me.glNormal3f(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glNormal3x_86(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glNormal3x
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glNormalPointer_87(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Buffer) Implements GL10.glNormalPointer
            Me.glNormalPointer(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glOrthof_88(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glOrthof
            Me.glOrthof(jp0, jp1, jp2, jp3, jp4, jp5)
        End Sub

        Private Sub jimpl_GL10_glOrthox_89(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer) Implements GL10.glOrthox
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPixelStorei_90(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPixelStorei
            Me.glPixelStorei(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glPointSize_91(ByVal jp0 As Single) Implements GL10.glPointSize
            Me.glPointSize(jp0)
        End Sub

        Private Sub jimpl_GL10_glPointSizex_92(ByVal jp0 As Integer) Implements GL10.glPointSizex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPolygonOffset_93(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glPolygonOffset
            Me.glPolygonOffset(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glPolygonOffsetx_94(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPolygonOffsetx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPopMatrix_95() Implements GL10.glPopMatrix
            Me.glPopMatrix()
        End Sub

        Private Sub jimpl_GL10_glPushMatrix_96() Implements GL10.glPushMatrix
            Me.glPushMatrix()
        End Sub

        Private Sub jimpl_GL10_glReadPixels_97(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Buffer) Implements GL10.glReadPixels
            Me.glReadPixels(jp0, jp1, jp2, jp3, jp4, jp5, jp6)
        End Sub

        Private Sub jimpl_GL10_glRotatef_98(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glRotatef
            Me.glRotatef(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glRotatex_99(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glRotatex
            Me.glRotatex(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glSampleCoverage_100(ByVal jp0 As Single, ByVal jp1 As Boolean) Implements GL10.glSampleCoverage
            Me.glSampleCoverage(jp0, jp1)
        End Sub

        Private Sub jimpl_GL10_glSampleCoveragex_101(ByVal jp0 As Integer, ByVal jp1 As Boolean) Implements GL10.glSampleCoveragex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glScalef_102(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glScalef
            Me.glScalef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glScalex_103(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glScalex
            Me.glScalex(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glScissor_104(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glScissor
            Me.glScissor(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glShadeModel_105(ByVal jp0 As Integer) Implements GL10.glShadeModel
            Me.glShadeModel(jp0)
        End Sub

        Private Sub jimpl_GL10_glStencilFunc_106(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilFunc
            Me.glStencilFunc(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glStencilMask_107(ByVal jp0 As Integer) Implements GL10.glStencilMask
            Me.glStencilMask(jp0)
        End Sub

        Private Sub jimpl_GL10_glStencilOp_108(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilOp
            Me.glStencilOp(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexCoordPointer_109(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glTexCoordPointer
            Me.glTexCoordPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glTexEnvf_110(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexEnvf
            Me.glTexEnvf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_111(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glTexEnvfv
            Me.glTexEnvfv(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_112(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glTexEnvfv
            Me.glTexEnvfv(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexEnvx_113(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTexEnvx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexEnvxv_114(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer(), ByVal jp3 As Integer) Implements GL10.glTexEnvxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexEnvxv_115(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As IntBuffer) Implements GL10.glTexEnvxv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexImage2D_116(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexImage2D
            Me.glTexImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glTexParameterf_117(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexParameterf
            Me.glTexParameterf(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexParameteri_118(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTexParameteri
            Me.glTexParameteri(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTexParameterx_119(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTexParameterx
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexSubImage2D_120(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexSubImage2D
            Me.glTexSubImage2D(jp0, jp1, jp2, jp3, jp4, jp5, jp6, jp7, jp8)
        End Sub

        Private Sub jimpl_GL10_glTranslatef_121(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glTranslatef
            Me.glTranslatef(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glTranslatex_122(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTranslatex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glVertexPointer_123(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glVertexPointer
            Me.glVertexPointer(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glViewport_124(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glViewport
            Me.glViewport(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_GL10_glBegin_125(ByVal jp0 As Integer) Implements GL10.glBegin
            Me.glBegin(jp0)
        End Sub

        Private Sub jimpl_GL10_glEnd_126() Implements GL10.glEnd
            Me.glEnd()
        End Sub

        Private Sub jimpl_GL10_glVertex3f_127(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glVertex3f
            Me.glVertex3f(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_GL10_glPolygonMode_128(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPolygonMode
            Me.glPolygonMode(jp0, jp1)
        End Sub
    End Class

End Namespace

