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

    Public Class WeakCrypt
        Public f_tsUtil As TsUtil
        Public f_abCrypt As AbCrypt
        Public Shared f_keys As String()
        Public Shared f_KEYMAX As Integer

        Shared Sub New()
            WeakCrypt.f_keys = New String() {"qwres6qewrupoi1132790jfahleavi89398", "143uk32lngf8675gt1tv9214uvt924ut9u9", "12kvjlvlkv11445v12951v512v9m51295v1", "gampipoiupg4g43y5u238tu2485u20u0932", "a93u5uu02s2d2g3259u4395u409u093u9vu", "nlkxzj90je3mln9l8l89qjf0j3v50j23r9j", "2lk5fn5j23nr8f0233vq35n23jn58vhy843", "9q24334m598t092tkn2iv0982456n425j9g", "5m9uvmt9436243m5v34g09d43i52ki35g99", "n123lr1iubiu2br32lv32rbu23b32ub2rlb", "va0u0iovji2ojpvj2oij22poiu4ov2uv28v", "bkk80gn2v9uc902340ut209pcup0u09utc9", "mn32m32neee23c42fn32nf3mf2n3fn2m3fm", "zcxpozo3423voizupovsijevnv3n33o33n3", "v0345324thv93h03893893vh893v8h3vhzz", "v8na898v8wyef9ty39yv98yaw39yeeyf8ye", "45zd36d34jg09434hfshp8uj9sy8s7cyr78", "b098yy0908vdvh983b2lb327980a76s5e5e", "v90y9v9p8y3r98pagsdgsagyr6y3985yhfh", "vblkzhhzp8yvzi8u4t9856456zy3rv8a388", "da7696023rgf28dssfa98asd879hg32hewe", "afo7d6ffkjb3jr3i34gb24ytuvu3jr3uryf", "4gijvqo8vq984hv984hj5j3511h832hf833"}
            WeakCrypt.f_KEYMAX = WeakCrypt.f_keys.Length
        End Sub

        Private Sub jfields_WeakCrypt()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_abCrypt = New AbCrypt(KeySpecFactory.getInstance().f_DES)
        End Sub
    

        Public Sub New(ByVal key As Integer)
            Me.jfields_WeakCrypt()
        Try
            Me.f_abCrypt.init(WeakCrypt.f_keys(key))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, "SuperCrypt(key)", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal value As String) As String
        Try
            Dim crypted As SByte() = Me.f_abCrypt.encrypt(Me.f_tsUtil.getByteArray(value))
            Return DatabaseEncoder.encode(crypted)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE("Encrypt Failed", Me, "encrypt", e)
            Return StringUtil.getInstance().f_EMPTY_STRING
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal value As String) As String
        Try
            Dim decrypted As SByte() = Me.f_abCrypt.decrypt(DatabaseEncoder.decode(value))
            Return JString.newString(decrypted)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            PreLogUtil.putOE("decrypt Failed", Me, "decrypt", e)
            Return StringUtil.getInstance().f_EMPTY_STRING
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

