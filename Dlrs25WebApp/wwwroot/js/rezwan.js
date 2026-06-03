var Ih = Object.defineProperty;
var Gh = (rt, at, mt) =>
  at in rt
    ? Ih(rt, at, { enumerable: !0, configurable: !0, writable: !0, value: mt })
    : (rt[at] = mt);
var z = (rt, at, mt) => Gh(rt, typeof at != "symbol" ? at + "" : at, mt);
import { c as ui } from "./commonjsHelpers.js";
(function () {
  try {
    var rt =
        typeof window < "u"
          ? window
          : typeof global < "u"
          ? global
          : typeof self < "u"
          ? self
          : {},
      at = new rt.Error().stack;
    at &&
      ((rt._sentryDebugIds = rt._sentryDebugIds || {}),
      (rt._sentryDebugIds[at] = "edd87e28-cd2f-424a-8db7-6ad132ee5888"),
      (rt._sentryDebugIdIdentifier =
        "sentry-dbid-edd87e28-cd2f-424a-8db7-6ad132ee5888"));
  } catch {}
})();
function Nh(rt, at) {
  for (var mt = 0; mt < at.length; mt++) {
    const jt = at[mt];
    if (typeof jt != "string" && !Array.isArray(jt)) {
      for (const Ut in jt)
        if (Ut !== "default" && !(Ut in rt)) {
          const ue = Object.getOwnPropertyDescriptor(jt, Ut);
          ue &&
            Object.defineProperty(
              rt,
              Ut,
              ue.get ? ue : { enumerable: !0, get: () => jt[Ut] }
            );
        }
    }
  }
  return Object.freeze(
    Object.defineProperty(rt, Symbol.toStringTag, { value: "Module" })
  );
}
var Jn = {};
(() => {
  var Un, zn;
  var rt = Object.create,
    at = Object.defineProperty,
    mt = Object.getOwnPropertyDescriptor,
    jt = Object.getOwnPropertyNames,
    Ut = Object.getPrototypeOf,
    ue = Object.prototype.hasOwnProperty,
    A = (t, e) => () => (e || t((e = { exports: {} }).exports, e), e.exports),
    Zn = (t, e, i, r) => {
      if ((e && typeof e == "object") || typeof e == "function")
        for (let n of jt(e))
          !ue.call(t, n) &&
            n !== i &&
            at(t, n, {
              get: () => e[n],
              enumerable: !(r = mt(e, n)) || r.enumerable,
            });
      return t;
    },
    Q = (t, e, i) => (
      (i = t != null ? rt(Ut(t)) : {}),
      Zn(
        e || !t || !t.__esModule
          ? at(i, "default", { value: t, enumerable: !0 })
          : i,
        t
      )
    ),
    Yn = A((t, e) => {
      function i() {
        (this.__data__ = []), (this.size = 0);
      }
      e.exports = i;
    }),
    Se = A((t, e) => {
      function i(r, n) {
        return r === n || (r !== r && n !== n);
      }
      e.exports = i;
    }),
    Te = A((t, e) => {
      var i = Se();
      function r(n, a) {
        for (var s = n.length; s--; ) if (i(n[s][0], a)) return s;
        return -1;
      }
      e.exports = r;
    }),
    Xn = A((t, e) => {
      var i = Te(),
        r = Array.prototype,
        n = r.splice;
      function a(s) {
        var o = this.__data__,
          l = i(o, s);
        if (l < 0) return !1;
        var u = o.length - 1;
        return l == u ? o.pop() : n.call(o, l, 1), --this.size, !0;
      }
      e.exports = a;
    }),
    Wn = A((t, e) => {
      var i = Te();
      function r(n) {
        var a = this.__data__,
          s = i(a, n);
        return s < 0 ? void 0 : a[s][1];
      }
      e.exports = r;
    }),
    Qn = A((t, e) => {
      var i = Te();
      function r(n) {
        return i(this.__data__, n) > -1;
      }
      e.exports = r;
    }),
    ta = A((t, e) => {
      var i = Te();
      function r(n, a) {
        var s = this.__data__,
          o = i(s, n);
        return o < 0 ? (++this.size, s.push([n, a])) : (s[o][1] = a), this;
      }
      e.exports = r;
    }),
    Pe = A((t, e) => {
      var i = Yn(),
        r = Xn(),
        n = Wn(),
        a = Qn(),
        s = ta();
      function o(l) {
        var u = -1,
          p = l == null ? 0 : l.length;
        for (this.clear(); ++u < p; ) {
          var c = l[u];
          this.set(c[0], c[1]);
        }
      }
      (o.prototype.clear = i),
        (o.prototype.delete = r),
        (o.prototype.get = n),
        (o.prototype.has = a),
        (o.prototype.set = s),
        (e.exports = o);
    }),
    ea = A((t, e) => {
      var i = Pe();
      function r() {
        (this.__data__ = new i()), (this.size = 0);
      }
      e.exports = r;
    }),
    ia = A((t, e) => {
      function i(r) {
        var n = this.__data__,
          a = n.delete(r);
        return (this.size = n.size), a;
      }
      e.exports = i;
    }),
    ra = A((t, e) => {
      function i(r) {
        return this.__data__.get(r);
      }
      e.exports = i;
    }),
    na = A((t, e) => {
      function i(r) {
        return this.__data__.has(r);
      }
      e.exports = i;
    }),
    lr = A((t, e) => {
      var i = typeof ui == "object" && ui && ui.Object === Object && ui;
      e.exports = i;
    }),
    Mt = A((t, e) => {
      var i = lr(),
        r = typeof self == "object" && self && self.Object === Object && self,
        n = i || r || Function("return this")();
      e.exports = n;
    }),
    De = A((t, e) => {
      var i = Mt(),
        r = i.Symbol;
      e.exports = r;
    }),
    aa = A((t, e) => {
      var i = De(),
        r = Object.prototype,
        n = r.hasOwnProperty,
        a = r.toString,
        s = i ? i.toStringTag : void 0;
      function o(l) {
        var u = n.call(l, s),
          p = l[s];
        try {
          l[s] = void 0;
          var c = !0;
        } catch {}
        var b = a.call(l);
        return c && (u ? (l[s] = p) : delete l[s]), b;
      }
      e.exports = o;
    }),
    sa = A((t, e) => {
      var i = Object.prototype,
        r = i.toString;
      function n(a) {
        return r.call(a);
      }
      e.exports = n;
    }),
    Zt = A((t, e) => {
      var i = De(),
        r = aa(),
        n = sa(),
        a = "[object Null]",
        s = "[object Undefined]",
        o = i ? i.toStringTag : void 0;
      function l(u) {
        return u == null
          ? u === void 0
            ? s
            : a
          : o && o in Object(u)
          ? r(u)
          : n(u);
      }
      e.exports = l;
    }),
    St = A((t, e) => {
      function i(r) {
        var n = typeof r;
        return r != null && (n == "object" || n == "function");
      }
      e.exports = i;
    }),
    pi = A((t, e) => {
      var i = Zt(),
        r = St(),
        n = "[object AsyncFunction]",
        a = "[object Function]",
        s = "[object GeneratorFunction]",
        o = "[object Proxy]";
      function l(u) {
        if (!r(u)) return !1;
        var p = i(u);
        return p == a || p == s || p == n || p == o;
      }
      e.exports = l;
    }),
    oa = A((t, e) => {
      var i = Mt(),
        r = i["__core-js_shared__"];
      e.exports = r;
    }),
    la = A((t, e) => {
      var i = oa(),
        r = (function () {
          var a = /[^.]+$/.exec((i && i.keys && i.keys.IE_PROTO) || "");
          return a ? "Symbol(src)_1." + a : "";
        })();
      function n(a) {
        return !!r && r in a;
      }
      e.exports = n;
    }),
    ur = A((t, e) => {
      var i = Function.prototype,
        r = i.toString;
      function n(a) {
        if (a != null) {
          try {
            return r.call(a);
          } catch {}
          try {
            return a + "";
          } catch {}
        }
        return "";
      }
      e.exports = n;
    }),
    ua = A((t, e) => {
      var i = pi(),
        r = la(),
        n = St(),
        a = ur(),
        s = /[\\^$.*+?()[\]{}|]/g,
        o = /^\[object .+?Constructor\]$/,
        l = Function.prototype,
        u = Object.prototype,
        p = l.toString,
        c = u.hasOwnProperty,
        b = RegExp(
          "^" +
            p
              .call(c)
              .replace(s, "\\$&")
              .replace(
                /hasOwnProperty|(function).*?(?=\\\()| for .+?(?=\\\])/g,
                "$1.*?"
              ) +
            "$"
        );
      function x(w) {
        if (!n(w) || r(w)) return !1;
        var F = i(w) ? b : o;
        return F.test(a(w));
      }
      e.exports = x;
    }),
    ha = A((t, e) => {
      function i(r, n) {
        return r == null ? void 0 : r[n];
      }
      e.exports = i;
    }),
    zt = A((t, e) => {
      var i = ua(),
        r = ha();
      function n(a, s) {
        var o = r(a, s);
        return i(o) ? o : void 0;
      }
      e.exports = n;
    }),
    ci = A((t, e) => {
      var i = zt(),
        r = Mt(),
        n = i(r, "Map");
      e.exports = n;
    }),
    Ae = A((t, e) => {
      var i = zt(),
        r = i(Object, "create");
      e.exports = r;
    }),
    pa = A((t, e) => {
      var i = Ae();
      function r() {
        (this.__data__ = i ? i(null) : {}), (this.size = 0);
      }
      e.exports = r;
    }),
    ca = A((t, e) => {
      function i(r) {
        var n = this.has(r) && delete this.__data__[r];
        return (this.size -= n ? 1 : 0), n;
      }
      e.exports = i;
    }),
    da = A((t, e) => {
      var i = Ae(),
        r = "__lodash_hash_undefined__",
        n = Object.prototype,
        a = n.hasOwnProperty;
      function s(o) {
        var l = this.__data__;
        if (i) {
          var u = l[o];
          return u === r ? void 0 : u;
        }
        return a.call(l, o) ? l[o] : void 0;
      }
      e.exports = s;
    }),
    ga = A((t, e) => {
      var i = Ae(),
        r = Object.prototype,
        n = r.hasOwnProperty;
      function a(s) {
        var o = this.__data__;
        return i ? o[s] !== void 0 : n.call(o, s);
      }
      e.exports = a;
    }),
    _a = A((t, e) => {
      var i = Ae(),
        r = "__lodash_hash_undefined__";
      function n(a, s) {
        var o = this.__data__;
        return (
          (this.size += this.has(a) ? 0 : 1),
          (o[a] = i && s === void 0 ? r : s),
          this
        );
      }
      e.exports = n;
    }),
    ma = A((t, e) => {
      var i = pa(),
        r = ca(),
        n = da(),
        a = ga(),
        s = _a();
      function o(l) {
        var u = -1,
          p = l == null ? 0 : l.length;
        for (this.clear(); ++u < p; ) {
          var c = l[u];
          this.set(c[0], c[1]);
        }
      }
      (o.prototype.clear = i),
        (o.prototype.delete = r),
        (o.prototype.get = n),
        (o.prototype.has = a),
        (o.prototype.set = s),
        (e.exports = o);
    }),
    fa = A((t, e) => {
      var i = ma(),
        r = Pe(),
        n = ci();
      function a() {
        (this.size = 0),
          (this.__data__ = {
            hash: new i(),
            map: new (n || r)(),
            string: new i(),
          });
      }
      e.exports = a;
    }),
    ya = A((t, e) => {
      function i(r) {
        var n = typeof r;
        return n == "string" || n == "number" || n == "symbol" || n == "boolean"
          ? r !== "__proto__"
          : r === null;
      }
      e.exports = i;
    }),
    Fe = A((t, e) => {
      var i = ya();
      function r(n, a) {
        var s = n.__data__;
        return i(a) ? s[typeof a == "string" ? "string" : "hash"] : s.map;
      }
      e.exports = r;
    }),
    La = A((t, e) => {
      var i = Fe();
      function r(n) {
        var a = i(this, n).delete(n);
        return (this.size -= a ? 1 : 0), a;
      }
      e.exports = r;
    }),
    ba = A((t, e) => {
      var i = Fe();
      function r(n) {
        return i(this, n).get(n);
      }
      e.exports = r;
    }),
    Ca = A((t, e) => {
      var i = Fe();
      function r(n) {
        return i(this, n).has(n);
      }
      e.exports = r;
    }),
    Ma = A((t, e) => {
      var i = Fe();
      function r(n, a) {
        var s = i(this, n),
          o = s.size;
        return s.set(n, a), (this.size += s.size == o ? 0 : 1), this;
      }
      e.exports = r;
    }),
    di = A((t, e) => {
      var i = fa(),
        r = La(),
        n = ba(),
        a = Ca(),
        s = Ma();
      function o(l) {
        var u = -1,
          p = l == null ? 0 : l.length;
        for (this.clear(); ++u < p; ) {
          var c = l[u];
          this.set(c[0], c[1]);
        }
      }
      (o.prototype.clear = i),
        (o.prototype.delete = r),
        (o.prototype.get = n),
        (o.prototype.has = a),
        (o.prototype.set = s),
        (e.exports = o);
    }),
    va = A((t, e) => {
      var i = Pe(),
        r = ci(),
        n = di(),
        a = 200;
      function s(o, l) {
        var u = this.__data__;
        if (u instanceof i) {
          var p = u.__data__;
          if (!r || p.length < a - 1)
            return p.push([o, l]), (this.size = ++u.size), this;
          u = this.__data__ = new n(p);
        }
        return u.set(o, l), (this.size = u.size), this;
      }
      e.exports = s;
    }),
    hr = A((t, e) => {
      var i = Pe(),
        r = ea(),
        n = ia(),
        a = ra(),
        s = na(),
        o = va();
      function l(u) {
        var p = (this.__data__ = new i(u));
        this.size = p.size;
      }
      (l.prototype.clear = r),
        (l.prototype.delete = n),
        (l.prototype.get = a),
        (l.prototype.has = s),
        (l.prototype.set = o),
        (e.exports = l);
    }),
    pr = A((t, e) => {
      var i = zt(),
        r = (function () {
          try {
            var n = i(Object, "defineProperty");
            return n({}, "", {}), n;
          } catch {}
        })();
      e.exports = r;
    }),
    gi = A((t, e) => {
      var i = pr();
      function r(n, a, s) {
        a == "__proto__" && i
          ? i(n, a, {
              configurable: !0,
              enumerable: !0,
              value: s,
              writable: !0,
            })
          : (n[a] = s);
      }
      e.exports = r;
    }),
    cr = A((t, e) => {
      var i = gi(),
        r = Se();
      function n(a, s, o) {
        ((o !== void 0 && !r(a[s], o)) || (o === void 0 && !(s in a))) &&
          i(a, s, o);
      }
      e.exports = n;
    }),
    ka = A((t, e) => {
      function i(r) {
        return function (n, a, s) {
          for (var o = -1, l = Object(n), u = s(n), p = u.length; p--; ) {
            var c = u[r ? p : ++o];
            if (a(l[c], c, l) === !1) break;
          }
          return n;
        };
      }
      e.exports = i;
    }),
    Ea = A((t, e) => {
      var i = ka(),
        r = i();
      e.exports = r;
    }),
    dr = A((t, e) => {
      var i = Mt(),
        r = typeof t == "object" && t && !t.nodeType && t,
        n = r && typeof e == "object" && e && !e.nodeType && e,
        a = n && n.exports === r,
        s = a ? i.Buffer : void 0,
        o = s ? s.allocUnsafe : void 0;
      function l(u, p) {
        if (p) return u.slice();
        var c = u.length,
          b = o ? o(c) : new u.constructor(c);
        return u.copy(b), b;
      }
      e.exports = l;
    }),
    xa = A((t, e) => {
      var i = Mt(),
        r = i.Uint8Array;
      e.exports = r;
    }),
    _i = A((t, e) => {
      var i = xa();
      function r(n) {
        var a = new n.constructor(n.byteLength);
        return new i(a).set(new i(n)), a;
      }
      e.exports = r;
    }),
    gr = A((t, e) => {
      var i = _i();
      function r(n, a) {
        var s = a ? i(n.buffer) : n.buffer;
        return new n.constructor(s, n.byteOffset, n.length);
      }
      e.exports = r;
    }),
    _r = A((t, e) => {
      function i(r, n) {
        var a = -1,
          s = r.length;
        for (n || (n = Array(s)); ++a < s; ) n[a] = r[a];
        return n;
      }
      e.exports = i;
    }),
    Ba = A((t, e) => {
      var i = St(),
        r = Object.create,
        n = (function () {
          function a() {}
          return function (s) {
            if (!i(s)) return {};
            if (r) return r(s);
            a.prototype = s;
            var o = new a();
            return (a.prototype = void 0), o;
          };
        })();
      e.exports = n;
    }),
    mr = A((t, e) => {
      function i(r, n) {
        return function (a) {
          return r(n(a));
        };
      }
      e.exports = i;
    }),
    mi = A((t, e) => {
      var i = mr(),
        r = i(Object.getPrototypeOf, Object);
      e.exports = r;
    }),
    fi = A((t, e) => {
      var i = Object.prototype;
      function r(n) {
        var a = n && n.constructor,
          s = (typeof a == "function" && a.prototype) || i;
        return n === s;
      }
      e.exports = r;
    }),
    fr = A((t, e) => {
      var i = Ba(),
        r = mi(),
        n = fi();
      function a(s) {
        return typeof s.constructor == "function" && !n(s) ? i(r(s)) : {};
      }
      e.exports = a;
    }),
    At = A((t, e) => {
      function i(r) {
        return r != null && typeof r == "object";
      }
      e.exports = i;
    }),
    wa = A((t, e) => {
      var i = Zt(),
        r = At(),
        n = "[object Arguments]";
      function a(s) {
        return r(s) && i(s) == n;
      }
      e.exports = a;
    }),
    yr = A((t, e) => {
      var i = wa(),
        r = At(),
        n = Object.prototype,
        a = n.hasOwnProperty,
        s = n.propertyIsEnumerable,
        o = i(
          (function () {
            return arguments;
          })()
        )
          ? i
          : function (l) {
              return r(l) && a.call(l, "callee") && !s.call(l, "callee");
            };
      e.exports = o;
    }),
    Vt = A((t, e) => {
      var i = Array.isArray;
      e.exports = i;
    }),
    Lr = A((t, e) => {
      var i = 9007199254740991;
      function r(n) {
        return typeof n == "number" && n > -1 && n % 1 == 0 && n <= i;
      }
      e.exports = r;
    }),
    Oe = A((t, e) => {
      var i = pi(),
        r = Lr();
      function n(a) {
        return a != null && r(a.length) && !i(a);
      }
      e.exports = n;
    }),
    br = A((t, e) => {
      var i = Oe(),
        r = At();
      function n(a) {
        return r(a) && i(a);
      }
      e.exports = n;
    }),
    Sa = A((t, e) => {
      function i() {
        return !1;
      }
      e.exports = i;
    }),
    yi = A((t, e) => {
      var i = Mt(),
        r = Sa(),
        n = typeof t == "object" && t && !t.nodeType && t,
        a = n && typeof e == "object" && e && !e.nodeType && e,
        s = a && a.exports === n,
        o = s ? i.Buffer : void 0,
        l = o ? o.isBuffer : void 0,
        u = l || r;
      e.exports = u;
    }),
    Ta = A((t, e) => {
      var i = Zt(),
        r = mi(),
        n = At(),
        a = "[object Object]",
        s = Function.prototype,
        o = Object.prototype,
        l = s.toString,
        u = o.hasOwnProperty,
        p = l.call(Object);
      function c(b) {
        if (!n(b) || i(b) != a) return !1;
        var x = r(b);
        if (x === null) return !0;
        var w = u.call(x, "constructor") && x.constructor;
        return typeof w == "function" && w instanceof w && l.call(w) == p;
      }
      e.exports = c;
    }),
    Pa = A((t, e) => {
      var i = Zt(),
        r = Lr(),
        n = At(),
        a = "[object Arguments]",
        s = "[object Array]",
        o = "[object Boolean]",
        l = "[object Date]",
        u = "[object Error]",
        p = "[object Function]",
        c = "[object Map]",
        b = "[object Number]",
        x = "[object Object]",
        w = "[object RegExp]",
        F = "[object Set]",
        O = "[object String]",
        I = "[object WeakMap]",
        f = "[object ArrayBuffer]",
        C = "[object DataView]",
        M = "[object Float32Array]",
        T = "[object Float64Array]",
        k = "[object Int8Array]",
        S = "[object Int16Array]",
        h = "[object Int32Array]",
        d = "[object Uint8Array]",
        m = "[object Uint8ClampedArray]",
        g = "[object Uint16Array]",
        _ = "[object Uint32Array]",
        y = {};
      (y[M] = y[T] = y[k] = y[S] = y[h] = y[d] = y[m] = y[g] = y[_] = !0),
        (y[a] =
          y[s] =
          y[f] =
          y[o] =
          y[C] =
          y[l] =
          y[u] =
          y[p] =
          y[c] =
          y[b] =
          y[x] =
          y[w] =
          y[F] =
          y[O] =
          y[I] =
            !1);
      function v(E) {
        return n(E) && r(E.length) && !!y[i(E)];
      }
      e.exports = v;
    }),
    Re = A((t, e) => {
      function i(r) {
        return function (n) {
          return r(n);
        };
      }
      e.exports = i;
    }),
    Li = A((t, e) => {
      var i = lr(),
        r = typeof t == "object" && t && !t.nodeType && t,
        n = r && typeof e == "object" && e && !e.nodeType && e,
        a = n && n.exports === r,
        s = a && i.process,
        o = (function () {
          try {
            var l = n && n.require && n.require("util").types;
            return l || (s && s.binding && s.binding("util"));
          } catch {}
        })();
      e.exports = o;
    }),
    Cr = A((t, e) => {
      var i = Pa(),
        r = Re(),
        n = Li(),
        a = n && n.isTypedArray,
        s = a ? r(a) : i;
      e.exports = s;
    }),
    Mr = A((t, e) => {
      function i(r, n) {
        if (
          !(n === "constructor" && typeof r[n] == "function") &&
          n != "__proto__"
        )
          return r[n];
      }
      e.exports = i;
    }),
    bi = A((t, e) => {
      var i = gi(),
        r = Se(),
        n = Object.prototype,
        a = n.hasOwnProperty;
      function s(o, l, u) {
        var p = o[l];
        (!(a.call(o, l) && r(p, u)) || (u === void 0 && !(l in o))) &&
          i(o, l, u);
      }
      e.exports = s;
    }),
    he = A((t, e) => {
      var i = bi(),
        r = gi();
      function n(a, s, o, l) {
        var u = !o;
        o || (o = {});
        for (var p = -1, c = s.length; ++p < c; ) {
          var b = s[p],
            x = l ? l(o[b], a[b], b, o, a) : void 0;
          x === void 0 && (x = a[b]), u ? r(o, b, x) : i(o, b, x);
        }
        return o;
      }
      e.exports = n;
    }),
    Da = A((t, e) => {
      function i(r, n) {
        for (var a = -1, s = Array(r); ++a < r; ) s[a] = n(a);
        return s;
      }
      e.exports = i;
    }),
    Ci = A((t, e) => {
      var i = 9007199254740991,
        r = /^(?:0|[1-9]\d*)$/;
      function n(a, s) {
        var o = typeof a;
        return (
          (s = s ?? i),
          !!s &&
            (o == "number" || (o != "symbol" && r.test(a))) &&
            a > -1 &&
            a % 1 == 0 &&
            a < s
        );
      }
      e.exports = n;
    }),
    vr = A((t, e) => {
      var i = Da(),
        r = yr(),
        n = Vt(),
        a = yi(),
        s = Ci(),
        o = Cr(),
        l = Object.prototype,
        u = l.hasOwnProperty;
      function p(c, b) {
        var x = n(c),
          w = !x && r(c),
          F = !x && !w && a(c),
          O = !x && !w && !F && o(c),
          I = x || w || F || O,
          f = I ? i(c.length, String) : [],
          C = f.length;
        for (var M in c)
          (b || u.call(c, M)) &&
            !(
              I &&
              (M == "length" ||
                (F && (M == "offset" || M == "parent")) ||
                (O &&
                  (M == "buffer" || M == "byteLength" || M == "byteOffset")) ||
                s(M, C))
            ) &&
            f.push(M);
        return f;
      }
      e.exports = p;
    }),
    Aa = A((t, e) => {
      function i(r) {
        var n = [];
        if (r != null) for (var a in Object(r)) n.push(a);
        return n;
      }
      e.exports = i;
    }),
    Fa = A((t, e) => {
      var i = St(),
        r = fi(),
        n = Aa(),
        a = Object.prototype,
        s = a.hasOwnProperty;
      function o(l) {
        if (!i(l)) return n(l);
        var u = r(l),
          p = [];
        for (var c in l)
          (c == "constructor" && (u || !s.call(l, c))) || p.push(c);
        return p;
      }
      e.exports = o;
    }),
    pe = A((t, e) => {
      var i = vr(),
        r = Fa(),
        n = Oe();
      function a(s) {
        return n(s) ? i(s, !0) : r(s);
      }
      e.exports = a;
    }),
    Oa = A((t, e) => {
      var i = he(),
        r = pe();
      function n(a) {
        return i(a, r(a));
      }
      e.exports = n;
    }),
    Ra = A((t, e) => {
      var i = cr(),
        r = dr(),
        n = gr(),
        a = _r(),
        s = fr(),
        o = yr(),
        l = Vt(),
        u = br(),
        p = yi(),
        c = pi(),
        b = St(),
        x = Ta(),
        w = Cr(),
        F = Mr(),
        O = Oa();
      function I(f, C, M, T, k, S, h) {
        var d = F(f, M),
          m = F(C, M),
          g = h.get(m);
        if (g) {
          i(f, M, g);
          return;
        }
        var _ = S ? S(d, m, M + "", f, C, h) : void 0,
          y = _ === void 0;
        if (y) {
          var v = l(m),
            E = !v && p(m),
            B = !v && !E && w(m);
          (_ = m),
            v || E || B
              ? l(d)
                ? (_ = d)
                : u(d)
                ? (_ = a(d))
                : E
                ? ((y = !1), (_ = r(m, !0)))
                : B
                ? ((y = !1), (_ = n(m, !0)))
                : (_ = [])
              : x(m) || o(m)
              ? ((_ = d), o(d) ? (_ = O(d)) : (!b(d) || c(d)) && (_ = s(m)))
              : (y = !1);
        }
        y && (h.set(m, _), k(_, m, T, S, h), h.delete(m)), i(f, M, _);
      }
      e.exports = I;
    }),
    Ia = A((t, e) => {
      var i = hr(),
        r = cr(),
        n = Ea(),
        a = Ra(),
        s = St(),
        o = pe(),
        l = Mr();
      function u(p, c, b, x, w) {
        p !== c &&
          n(
            c,
            function (F, O) {
              if ((w || (w = new i()), s(F))) a(p, c, O, b, u, x, w);
              else {
                var I = x ? x(l(p, O), F, O + "", p, c, w) : void 0;
                I === void 0 && (I = F), r(p, O, I);
              }
            },
            o
          );
      }
      e.exports = u;
    }),
    kr = A((t, e) => {
      function i(r) {
        return r;
      }
      e.exports = i;
    }),
    Ga = A((t, e) => {
      function i(r, n, a) {
        switch (a.length) {
          case 0:
            return r.call(n);
          case 1:
            return r.call(n, a[0]);
          case 2:
            return r.call(n, a[0], a[1]);
          case 3:
            return r.call(n, a[0], a[1], a[2]);
        }
        return r.apply(n, a);
      }
      e.exports = i;
    }),
    Na = A((t, e) => {
      var i = Ga(),
        r = Math.max;
      function n(a, s, o) {
        return (
          (s = r(s === void 0 ? a.length - 1 : s, 0)),
          function () {
            for (
              var l = arguments, u = -1, p = r(l.length - s, 0), c = Array(p);
              ++u < p;

            )
              c[u] = l[s + u];
            u = -1;
            for (var b = Array(s + 1); ++u < s; ) b[u] = l[u];
            return (b[s] = o(c)), i(a, this, b);
          }
        );
      }
      e.exports = n;
    }),
    ja = A((t, e) => {
      function i(r) {
        return function () {
          return r;
        };
      }
      e.exports = i;
    }),
    Ua = A((t, e) => {
      var i = ja(),
        r = pr(),
        n = kr(),
        a = r
          ? function (s, o) {
              return r(s, "toString", {
                configurable: !0,
                enumerable: !1,
                value: i(o),
                writable: !0,
              });
            }
          : n;
      e.exports = a;
    }),
    za = A((t, e) => {
      var i = 800,
        r = 16,
        n = Date.now;
      function a(s) {
        var o = 0,
          l = 0;
        return function () {
          var u = n(),
            p = r - (u - l);
          if (((l = u), p > 0)) {
            if (++o >= i) return arguments[0];
          } else o = 0;
          return s.apply(void 0, arguments);
        };
      }
      e.exports = a;
    }),
    Va = A((t, e) => {
      var i = Ua(),
        r = za(),
        n = r(i);
      e.exports = n;
    }),
    Er = A((t, e) => {
      var i = kr(),
        r = Na(),
        n = Va();
      function a(s, o) {
        return n(r(s, o, i), s + "");
      }
      e.exports = a;
    }),
    Ka = A((t, e) => {
      var i = Se(),
        r = Oe(),
        n = Ci(),
        a = St();
      function s(o, l, u) {
        if (!a(u)) return !1;
        var p = typeof l;
        return (
          p == "number" ? r(u) && n(l, u.length) : p == "string" && l in u
        )
          ? i(u[l], o)
          : !1;
      }
      e.exports = s;
    }),
    qa = A((t, e) => {
      var i = Er(),
        r = Ka();
      function n(a) {
        return i(function (s, o) {
          var l = -1,
            u = o.length,
            p = u > 1 ? o[u - 1] : void 0,
            c = u > 2 ? o[2] : void 0;
          for (
            p = a.length > 3 && typeof p == "function" ? (u--, p) : void 0,
              c && r(o[0], o[1], c) && ((p = u < 3 ? void 0 : p), (u = 1)),
              s = Object(s);
            ++l < u;

          ) {
            var b = o[l];
            b && a(s, b, l, p);
          }
          return s;
        });
      }
      e.exports = n;
    }),
    Ie = A((t, e) => {
      var i = Ia(),
        r = qa(),
        n = r(function (a, s, o) {
          i(a, s, o);
        });
      e.exports = n;
    }),
    Mi = A((t, e) => {
      var i = Zt(),
        r = At(),
        n = "[object Symbol]";
      function a(s) {
        return typeof s == "symbol" || (r(s) && i(s) == n);
      }
      e.exports = a;
    }),
    Ha = A((t, e) => {
      var i = Vt(),
        r = Mi(),
        n = /\.|\[(?:[^[\]]*|(["'])(?:(?!\1)[^\\]|\\.)*?\1)\]/,
        a = /^\w*$/;
      function s(o, l) {
        if (i(o)) return !1;
        var u = typeof o;
        return u == "number" ||
          u == "symbol" ||
          u == "boolean" ||
          o == null ||
          r(o)
          ? !0
          : a.test(o) || !n.test(o) || (l != null && o in Object(l));
      }
      e.exports = s;
    }),
    Ja = A((t, e) => {
      var i = di(),
        r = "Expected a function";
      function n(a, s) {
        if (typeof a != "function" || (s != null && typeof s != "function"))
          throw new TypeError(r);
        var o = function () {
          var l = arguments,
            u = s ? s.apply(this, l) : l[0],
            p = o.cache;
          if (p.has(u)) return p.get(u);
          var c = a.apply(this, l);
          return (o.cache = p.set(u, c) || p), c;
        };
        return (o.cache = new (n.Cache || i)()), o;
      }
      (n.Cache = i), (e.exports = n);
    }),
    $a = A((t, e) => {
      var i = Ja(),
        r = 500;
      function n(a) {
        var s = i(a, function (l) {
            return o.size === r && o.clear(), l;
          }),
          o = s.cache;
        return s;
      }
      e.exports = n;
    }),
    Za = A((t, e) => {
      var i = $a(),
        r =
          /[^.[\]]+|\[(?:(-?\d+(?:\.\d+)?)|(["'])((?:(?!\2)[^\\]|\\.)*?)\2)\]|(?=(?:\.|\[\])(?:\.|\[\]|$))/g,
        n = /\\(\\)?/g,
        a = i(function (s) {
          var o = [];
          return (
            s.charCodeAt(0) === 46 && o.push(""),
            s.replace(r, function (l, u, p, c) {
              o.push(p ? c.replace(n, "$1") : u || l);
            }),
            o
          );
        });
      e.exports = a;
    }),
    vi = A((t, e) => {
      function i(r, n) {
        for (var a = -1, s = r == null ? 0 : r.length, o = Array(s); ++a < s; )
          o[a] = n(r[a], a, r);
        return o;
      }
      e.exports = i;
    }),
    Ya = A((t, e) => {
      var i = De(),
        r = vi(),
        n = Vt(),
        a = Mi(),
        s = 1 / 0,
        o = i ? i.prototype : void 0,
        l = o ? o.toString : void 0;
      function u(p) {
        if (typeof p == "string") return p;
        if (n(p)) return r(p, u) + "";
        if (a(p)) return l ? l.call(p) : "";
        var c = p + "";
        return c == "0" && 1 / p == -s ? "-0" : c;
      }
      e.exports = u;
    }),
    Xa = A((t, e) => {
      var i = Ya();
      function r(n) {
        return n == null ? "" : i(n);
      }
      e.exports = r;
    }),
    xr = A((t, e) => {
      var i = Vt(),
        r = Ha(),
        n = Za(),
        a = Xa();
      function s(o, l) {
        return i(o) ? o : r(o, l) ? [o] : n(a(o));
      }
      e.exports = s;
    }),
    Br = A((t, e) => {
      var i = Mi(),
        r = 1 / 0;
      function n(a) {
        if (typeof a == "string" || i(a)) return a;
        var s = a + "";
        return s == "0" && 1 / a == -r ? "-0" : s;
      }
      e.exports = n;
    }),
    Wa = A((t, e) => {
      var i = xr(),
        r = Br();
      function n(a, s) {
        s = i(s, a);
        for (var o = 0, l = s.length; a != null && o < l; ) a = a[r(s[o++])];
        return o && o == l ? a : void 0;
      }
      e.exports = n;
    }),
    vt = A((t, e) => {
      var i = Wa();
      function r(n, a, s) {
        var o = n == null ? void 0 : i(n, a);
        return o === void 0 ? s : o;
      }
      e.exports = r;
    }),
    Qa = A((t, e) => {
      (function (i, r) {
        typeof t == "object" && typeof e < "u"
          ? (e.exports = r())
          : ((i = i || self).RBush = r());
      })(t, function () {
        function i(f, C, M, T, k) {
          (function S(h, d, m, g, _) {
            for (; g > m; ) {
              if (g - m > 600) {
                var y = g - m + 1,
                  v = d - m + 1,
                  E = Math.log(y),
                  B = 0.5 * Math.exp((2 * E) / 3),
                  P =
                    0.5 *
                    Math.sqrt((E * B * (y - B)) / y) *
                    (v - y / 2 < 0 ? -1 : 1),
                  D = Math.max(m, Math.floor(d - (v * B) / y + P)),
                  R = Math.min(g, Math.floor(d + ((y - v) * B) / y + P));
                S(h, d, D, R, _);
              }
              var G = h[d],
                j = m,
                U = g;
              for (r(h, m, d), _(h[g], G) > 0 && r(h, m, g); j < U; ) {
                for (r(h, j, U), j++, U--; _(h[j], G) < 0; ) j++;
                for (; _(h[U], G) > 0; ) U--;
              }
              _(h[m], G) === 0 ? r(h, m, U) : r(h, ++U, g),
                U <= d && (m = U + 1),
                d <= U && (g = U - 1);
            }
          })(f, C, M || 0, T || f.length - 1, k || n);
        }
        function r(f, C, M) {
          var T = f[C];
          (f[C] = f[M]), (f[M] = T);
        }
        function n(f, C) {
          return f < C ? -1 : f > C ? 1 : 0;
        }
        var a = function (f) {
          f === void 0 && (f = 9),
            (this._maxEntries = Math.max(4, f)),
            (this._minEntries = Math.max(2, Math.ceil(0.4 * this._maxEntries))),
            this.clear();
        };
        function s(f, C, M) {
          if (!M) return C.indexOf(f);
          for (var T = 0; T < C.length; T++) if (M(f, C[T])) return T;
          return -1;
        }
        function o(f, C) {
          l(f, 0, f.children.length, C, f);
        }
        function l(f, C, M, T, k) {
          k || (k = O(null)),
            (k.minX = 1 / 0),
            (k.minY = 1 / 0),
            (k.maxX = -1 / 0),
            (k.maxY = -1 / 0);
          for (var S = C; S < M; S++) {
            var h = f.children[S];
            u(k, f.leaf ? T(h) : h);
          }
          return k;
        }
        function u(f, C) {
          return (
            (f.minX = Math.min(f.minX, C.minX)),
            (f.minY = Math.min(f.minY, C.minY)),
            (f.maxX = Math.max(f.maxX, C.maxX)),
            (f.maxY = Math.max(f.maxY, C.maxY)),
            f
          );
        }
        function p(f, C) {
          return f.minX - C.minX;
        }
        function c(f, C) {
          return f.minY - C.minY;
        }
        function b(f) {
          return (f.maxX - f.minX) * (f.maxY - f.minY);
        }
        function x(f) {
          return f.maxX - f.minX + (f.maxY - f.minY);
        }
        function w(f, C) {
          return (
            f.minX <= C.minX &&
            f.minY <= C.minY &&
            C.maxX <= f.maxX &&
            C.maxY <= f.maxY
          );
        }
        function F(f, C) {
          return (
            C.minX <= f.maxX &&
            C.minY <= f.maxY &&
            C.maxX >= f.minX &&
            C.maxY >= f.minY
          );
        }
        function O(f) {
          return {
            children: f,
            height: 1,
            leaf: !0,
            minX: 1 / 0,
            minY: 1 / 0,
            maxX: -1 / 0,
            maxY: -1 / 0,
          };
        }
        function I(f, C, M, T, k) {
          for (var S = [C, M]; S.length; )
            if (!((M = S.pop()) - (C = S.pop()) <= T)) {
              var h = C + Math.ceil((M - C) / T / 2) * T;
              i(f, h, C, M, k), S.push(C, h, h, M);
            }
        }
        return (
          (a.prototype.all = function () {
            return this._all(this.data, []);
          }),
          (a.prototype.search = function (f) {
            var C = this.data,
              M = [];
            if (!F(f, C)) return M;
            for (var T = this.toBBox, k = []; C; ) {
              for (var S = 0; S < C.children.length; S++) {
                var h = C.children[S],
                  d = C.leaf ? T(h) : h;
                F(f, d) &&
                  (C.leaf ? M.push(h) : w(f, d) ? this._all(h, M) : k.push(h));
              }
              C = k.pop();
            }
            return M;
          }),
          (a.prototype.collides = function (f) {
            var C = this.data;
            if (!F(f, C)) return !1;
            for (var M = []; C; ) {
              for (var T = 0; T < C.children.length; T++) {
                var k = C.children[T],
                  S = C.leaf ? this.toBBox(k) : k;
                if (F(f, S)) {
                  if (C.leaf || w(f, S)) return !0;
                  M.push(k);
                }
              }
              C = M.pop();
            }
            return !1;
          }),
          (a.prototype.load = function (f) {
            if (!f || !f.length) return this;
            if (f.length < this._minEntries) {
              for (var C = 0; C < f.length; C++) this.insert(f[C]);
              return this;
            }
            var M = this._build(f.slice(), 0, f.length - 1, 0);
            if (this.data.children.length)
              if (this.data.height === M.height) this._splitRoot(this.data, M);
              else {
                if (this.data.height < M.height) {
                  var T = this.data;
                  (this.data = M), (M = T);
                }
                this._insert(M, this.data.height - M.height - 1, !0);
              }
            else this.data = M;
            return this;
          }),
          (a.prototype.insert = function (f) {
            return f && this._insert(f, this.data.height - 1), this;
          }),
          (a.prototype.clear = function () {
            return (this.data = O([])), this;
          }),
          (a.prototype.remove = function (f, C) {
            if (!f) return this;
            for (
              var M, T, k, S = this.data, h = this.toBBox(f), d = [], m = [];
              S || d.length;

            ) {
              if (
                (S ||
                  ((S = d.pop()),
                  (T = d[d.length - 1]),
                  (M = m.pop()),
                  (k = !0)),
                S.leaf)
              ) {
                var g = s(f, S.children, C);
                if (g !== -1)
                  return (
                    S.children.splice(g, 1), d.push(S), this._condense(d), this
                  );
              }
              k || S.leaf || !w(S, h)
                ? T
                  ? (M++, (S = T.children[M]), (k = !1))
                  : (S = null)
                : (d.push(S), m.push(M), (M = 0), (T = S), (S = S.children[0]));
            }
            return this;
          }),
          (a.prototype.toBBox = function (f) {
            return f;
          }),
          (a.prototype.compareMinX = function (f, C) {
            return f.minX - C.minX;
          }),
          (a.prototype.compareMinY = function (f, C) {
            return f.minY - C.minY;
          }),
          (a.prototype.toJSON = function () {
            return this.data;
          }),
          (a.prototype.fromJSON = function (f) {
            return (this.data = f), this;
          }),
          (a.prototype._all = function (f, C) {
            for (var M = []; f; )
              f.leaf
                ? C.push.apply(C, f.children)
                : M.push.apply(M, f.children),
                (f = M.pop());
            return C;
          }),
          (a.prototype._build = function (f, C, M, T) {
            var k,
              S = M - C + 1,
              h = this._maxEntries;
            if (S <= h) return o((k = O(f.slice(C, M + 1))), this.toBBox), k;
            T ||
              ((T = Math.ceil(Math.log(S) / Math.log(h))),
              (h = Math.ceil(S / Math.pow(h, T - 1)))),
              ((k = O([])).leaf = !1),
              (k.height = T);
            var d = Math.ceil(S / h),
              m = d * Math.ceil(Math.sqrt(h));
            I(f, C, M, m, this.compareMinX);
            for (var g = C; g <= M; g += m) {
              var _ = Math.min(g + m - 1, M);
              I(f, g, _, d, this.compareMinY);
              for (var y = g; y <= _; y += d) {
                var v = Math.min(y + d - 1, _);
                k.children.push(this._build(f, y, v, T - 1));
              }
            }
            return o(k, this.toBBox), k;
          }),
          (a.prototype._chooseSubtree = function (f, C, M, T) {
            for (; T.push(C), !C.leaf && T.length - 1 !== M; ) {
              for (
                var k = 1 / 0, S = 1 / 0, h = void 0, d = 0;
                d < C.children.length;
                d++
              ) {
                var m = C.children[d],
                  g = b(m),
                  _ =
                    ((y = f),
                    (v = m),
                    (Math.max(v.maxX, y.maxX) - Math.min(v.minX, y.minX)) *
                      (Math.max(v.maxY, y.maxY) - Math.min(v.minY, y.minY)) -
                      g);
                _ < S
                  ? ((S = _), (k = g < k ? g : k), (h = m))
                  : _ === S && g < k && ((k = g), (h = m));
              }
              C = h || C.children[0];
            }
            var y, v;
            return C;
          }),
          (a.prototype._insert = function (f, C, M) {
            var T = M ? f : this.toBBox(f),
              k = [],
              S = this._chooseSubtree(T, this.data, C, k);
            for (
              S.children.push(f), u(S, T);
              C >= 0 && k[C].children.length > this._maxEntries;

            )
              this._split(k, C), C--;
            this._adjustParentBBoxes(T, k, C);
          }),
          (a.prototype._split = function (f, C) {
            var M = f[C],
              T = M.children.length,
              k = this._minEntries;
            this._chooseSplitAxis(M, k, T);
            var S = this._chooseSplitIndex(M, k, T),
              h = O(M.children.splice(S, M.children.length - S));
            (h.height = M.height),
              (h.leaf = M.leaf),
              o(M, this.toBBox),
              o(h, this.toBBox),
              C ? f[C - 1].children.push(h) : this._splitRoot(M, h);
          }),
          (a.prototype._splitRoot = function (f, C) {
            (this.data = O([f, C])),
              (this.data.height = f.height + 1),
              (this.data.leaf = !1),
              o(this.data, this.toBBox);
          }),
          (a.prototype._chooseSplitIndex = function (f, C, M) {
            for (
              var T, k, S, h, d, m, g, _ = 1 / 0, y = 1 / 0, v = C;
              v <= M - C;
              v++
            ) {
              var E = l(f, 0, v, this.toBBox),
                B = l(f, v, M, this.toBBox),
                P =
                  ((k = E),
                  (S = B),
                  (h = void 0),
                  (d = void 0),
                  (m = void 0),
                  (g = void 0),
                  (h = Math.max(k.minX, S.minX)),
                  (d = Math.max(k.minY, S.minY)),
                  (m = Math.min(k.maxX, S.maxX)),
                  (g = Math.min(k.maxY, S.maxY)),
                  Math.max(0, m - h) * Math.max(0, g - d)),
                D = b(E) + b(B);
              P < _
                ? ((_ = P), (T = v), (y = D < y ? D : y))
                : P === _ && D < y && ((y = D), (T = v));
            }
            return T || M - C;
          }),
          (a.prototype._chooseSplitAxis = function (f, C, M) {
            var T = f.leaf ? this.compareMinX : p,
              k = f.leaf ? this.compareMinY : c;
            this._allDistMargin(f, C, M, T) < this._allDistMargin(f, C, M, k) &&
              f.children.sort(T);
          }),
          (a.prototype._allDistMargin = function (f, C, M, T) {
            f.children.sort(T);
            for (
              var k = this.toBBox,
                S = l(f, 0, C, k),
                h = l(f, M - C, M, k),
                d = x(S) + x(h),
                m = C;
              m < M - C;
              m++
            ) {
              var g = f.children[m];
              u(S, f.leaf ? k(g) : g), (d += x(S));
            }
            for (var _ = M - C - 1; _ >= C; _--) {
              var y = f.children[_];
              u(h, f.leaf ? k(y) : y), (d += x(h));
            }
            return d;
          }),
          (a.prototype._adjustParentBBoxes = function (f, C, M) {
            for (var T = M; T >= 0; T--) u(C[T], f);
          }),
          (a.prototype._condense = function (f) {
            for (var C = f.length - 1, M = void 0; C >= 0; C--)
              f[C].children.length === 0
                ? C > 0
                  ? (M = f[C - 1].children).splice(M.indexOf(f[C]), 1)
                  : this.clear()
                : o(f[C], this.toBBox);
          }),
          a
        );
      });
    }),
    wr = A((t) => {
      Object.defineProperty(t, "__esModule", { value: !0 }),
        (t.earthRadius = 63710088e-1),
        (t.factors = {
          centimeters: t.earthRadius * 100,
          centimetres: t.earthRadius * 100,
          degrees: t.earthRadius / 111325,
          feet: t.earthRadius * 3.28084,
          inches: t.earthRadius * 39.37,
          kilometers: t.earthRadius / 1e3,
          kilometres: t.earthRadius / 1e3,
          meters: t.earthRadius,
          metres: t.earthRadius,
          miles: t.earthRadius / 1609.344,
          millimeters: t.earthRadius * 1e3,
          millimetres: t.earthRadius * 1e3,
          nauticalmiles: t.earthRadius / 1852,
          radians: 1,
          yards: t.earthRadius * 1.0936,
        }),
        (t.unitsFactors = {
          centimeters: 100,
          centimetres: 100,
          degrees: 1 / 111325,
          feet: 3.28084,
          inches: 39.37,
          kilometers: 1 / 1e3,
          kilometres: 1 / 1e3,
          meters: 1,
          metres: 1,
          miles: 1 / 1609.344,
          millimeters: 1e3,
          millimetres: 1e3,
          nauticalmiles: 1 / 1852,
          radians: 1 / t.earthRadius,
          yards: 1.0936133,
        }),
        (t.areaFactors = {
          acres: 247105e-9,
          centimeters: 1e4,
          centimetres: 1e4,
          feet: 10.763910417,
          hectares: 1e-4,
          inches: 1550.003100006,
          kilometers: 1e-6,
          kilometres: 1e-6,
          meters: 1,
          metres: 1,
          miles: 386e-9,
          millimeters: 1e6,
          millimetres: 1e6,
          yards: 1.195990046,
        });
      function e(g, _, y) {
        y === void 0 && (y = {});
        var v = { type: "Feature" };
        return (
          (y.id === 0 || y.id) && (v.id = y.id),
          y.bbox && (v.bbox = y.bbox),
          (v.properties = _ || {}),
          (v.geometry = g),
          v
        );
      }
      t.feature = e;
      function i(g, _, y) {
        switch (g) {
          case "Point":
            return r(_).geometry;
          case "LineString":
            return o(_).geometry;
          case "Polygon":
            return a(_).geometry;
          case "MultiPoint":
            return c(_).geometry;
          case "MultiLineString":
            return p(_).geometry;
          case "MultiPolygon":
            return b(_).geometry;
          default:
            throw new Error(g + " is invalid");
        }
      }
      t.geometry = i;
      function r(g, _, y) {
        if ((y === void 0 && (y = {}), !g))
          throw new Error("coordinates is required");
        if (!Array.isArray(g)) throw new Error("coordinates must be an Array");
        if (g.length < 2)
          throw new Error("coordinates must be at least 2 numbers long");
        if (!S(g[0]) || !S(g[1]))
          throw new Error("coordinates must contain numbers");
        var v = { type: "Point", coordinates: g };
        return e(v, _, y);
      }
      t.point = r;
      function n(g, _, y) {
        return (
          y === void 0 && (y = {}),
          u(
            g.map(function (v) {
              return r(v, _);
            }),
            y
          )
        );
      }
      t.points = n;
      function a(g, _, y) {
        y === void 0 && (y = {});
        for (var v = 0, E = g; v < E.length; v++) {
          var B = E[v];
          if (B.length < 4)
            throw new Error(
              "Each LinearRing of a Polygon must have 4 or more Positions."
            );
          for (var P = 0; P < B[B.length - 1].length; P++)
            if (B[B.length - 1][P] !== B[0][P])
              throw new Error("First and last Position are not equivalent.");
        }
        var D = { type: "Polygon", coordinates: g };
        return e(D, _, y);
      }
      t.polygon = a;
      function s(g, _, y) {
        return (
          y === void 0 && (y = {}),
          u(
            g.map(function (v) {
              return a(v, _);
            }),
            y
          )
        );
      }
      t.polygons = s;
      function o(g, _, y) {
        if ((y === void 0 && (y = {}), g.length < 2))
          throw new Error(
            "coordinates must be an array of two or more positions"
          );
        var v = { type: "LineString", coordinates: g };
        return e(v, _, y);
      }
      t.lineString = o;
      function l(g, _, y) {
        return (
          y === void 0 && (y = {}),
          u(
            g.map(function (v) {
              return o(v, _);
            }),
            y
          )
        );
      }
      t.lineStrings = l;
      function u(g, _) {
        _ === void 0 && (_ = {});
        var y = { type: "FeatureCollection" };
        return (
          _.id && (y.id = _.id),
          _.bbox && (y.bbox = _.bbox),
          (y.features = g),
          y
        );
      }
      t.featureCollection = u;
      function p(g, _, y) {
        y === void 0 && (y = {});
        var v = { type: "MultiLineString", coordinates: g };
        return e(v, _, y);
      }
      t.multiLineString = p;
      function c(g, _, y) {
        y === void 0 && (y = {});
        var v = { type: "MultiPoint", coordinates: g };
        return e(v, _, y);
      }
      t.multiPoint = c;
      function b(g, _, y) {
        y === void 0 && (y = {});
        var v = { type: "MultiPolygon", coordinates: g };
        return e(v, _, y);
      }
      t.multiPolygon = b;
      function x(g, _, y) {
        y === void 0 && (y = {});
        var v = { type: "GeometryCollection", geometries: g };
        return e(v, _, y);
      }
      t.geometryCollection = x;
      function w(g, _) {
        if ((_ === void 0 && (_ = 0), _ && !(_ >= 0)))
          throw new Error("precision must be a positive number");
        var y = Math.pow(10, _ || 0);
        return Math.round(g * y) / y;
      }
      t.round = w;
      function F(g, _) {
        _ === void 0 && (_ = "kilometers");
        var y = t.factors[_];
        if (!y) throw new Error(_ + " units is invalid");
        return g * y;
      }
      t.radiansToLength = F;
      function O(g, _) {
        _ === void 0 && (_ = "kilometers");
        var y = t.factors[_];
        if (!y) throw new Error(_ + " units is invalid");
        return g / y;
      }
      t.lengthToRadians = O;
      function I(g, _) {
        return C(O(g, _));
      }
      t.lengthToDegrees = I;
      function f(g) {
        var _ = g % 360;
        return _ < 0 && (_ += 360), _;
      }
      t.bearingToAzimuth = f;
      function C(g) {
        var _ = g % (2 * Math.PI);
        return (_ * 180) / Math.PI;
      }
      t.radiansToDegrees = C;
      function M(g) {
        var _ = g % 360;
        return (_ * Math.PI) / 180;
      }
      t.degreesToRadians = M;
      function T(g, _, y) {
        if (
          (_ === void 0 && (_ = "kilometers"),
          y === void 0 && (y = "kilometers"),
          !(g >= 0))
        )
          throw new Error("length must be a positive number");
        return F(O(g, _), y);
      }
      t.convertLength = T;
      function k(g, _, y) {
        if (
          (_ === void 0 && (_ = "meters"),
          y === void 0 && (y = "kilometers"),
          !(g >= 0))
        )
          throw new Error("area must be a positive number");
        var v = t.areaFactors[_];
        if (!v) throw new Error("invalid original units");
        var E = t.areaFactors[y];
        if (!E) throw new Error("invalid final units");
        return (g / v) * E;
      }
      t.convertArea = k;
      function S(g) {
        return !isNaN(g) && g !== null && !Array.isArray(g);
      }
      t.isNumber = S;
      function h(g) {
        return !!g && g.constructor === Object;
      }
      t.isObject = h;
      function d(g) {
        if (!g) throw new Error("bbox is required");
        if (!Array.isArray(g)) throw new Error("bbox must be an Array");
        if (g.length !== 4 && g.length !== 6)
          throw new Error("bbox must be an Array of 4 or 6 numbers");
        g.forEach(function (_) {
          if (!S(_)) throw new Error("bbox must only contain numbers");
        });
      }
      t.validateBBox = d;
      function m(g) {
        if (!g) throw new Error("id is required");
        if (["string", "number"].indexOf(typeof g) === -1)
          throw new Error("id must be a number or a string");
      }
      t.validateId = m;
    }),
    Sr = A((t) => {
      Object.defineProperty(t, "__esModule", { value: !0 });
      var e = wr();
      function i(C, M, T) {
        if (C !== null)
          for (
            var k,
              S,
              h,
              d,
              m,
              g,
              _,
              y = 0,
              v = 0,
              E,
              B = C.type,
              P = B === "FeatureCollection",
              D = B === "Feature",
              R = P ? C.features.length : 1,
              G = 0;
            G < R;
            G++
          ) {
            (_ = P ? C.features[G].geometry : D ? C.geometry : C),
              (E = _ ? _.type === "GeometryCollection" : !1),
              (m = E ? _.geometries.length : 1);
            for (var j = 0; j < m; j++) {
              var U = 0,
                q = 0;
              if (((d = E ? _.geometries[j] : _), d !== null)) {
                g = d.coordinates;
                var H = d.type;
                switch (
                  ((y = T && (H === "Polygon" || H === "MultiPolygon") ? 1 : 0),
                  H)
                ) {
                  case null:
                    break;
                  case "Point":
                    if (M(g, v, G, U, q) === !1) return !1;
                    v++, U++;
                    break;
                  case "LineString":
                  case "MultiPoint":
                    for (k = 0; k < g.length; k++) {
                      if (M(g[k], v, G, U, q) === !1) return !1;
                      v++, H === "MultiPoint" && U++;
                    }
                    H === "LineString" && U++;
                    break;
                  case "Polygon":
                  case "MultiLineString":
                    for (k = 0; k < g.length; k++) {
                      for (S = 0; S < g[k].length - y; S++) {
                        if (M(g[k][S], v, G, U, q) === !1) return !1;
                        v++;
                      }
                      H === "MultiLineString" && U++, H === "Polygon" && q++;
                    }
                    H === "Polygon" && U++;
                    break;
                  case "MultiPolygon":
                    for (k = 0; k < g.length; k++) {
                      for (q = 0, S = 0; S < g[k].length; S++) {
                        for (h = 0; h < g[k][S].length - y; h++) {
                          if (M(g[k][S][h], v, G, U, q) === !1) return !1;
                          v++;
                        }
                        q++;
                      }
                      U++;
                    }
                    break;
                  case "GeometryCollection":
                    for (k = 0; k < d.geometries.length; k++)
                      if (i(d.geometries[k], M, T) === !1) return !1;
                    break;
                  default:
                    throw new Error("Unknown Geometry Type");
                }
              }
            }
          }
      }
      function r(C, M, T, k) {
        var S = T;
        return (
          i(
            C,
            function (h, d, m, g, _) {
              d === 0 && T === void 0 ? (S = h) : (S = M(S, h, d, m, g, _));
            },
            k
          ),
          S
        );
      }
      function n(C, M) {
        var T;
        switch (C.type) {
          case "FeatureCollection":
            for (
              T = 0;
              T < C.features.length && M(C.features[T].properties, T) !== !1;
              T++
            );
            break;
          case "Feature":
            M(C.properties, 0);
            break;
        }
      }
      function a(C, M, T) {
        var k = T;
        return (
          n(C, function (S, h) {
            h === 0 && T === void 0 ? (k = S) : (k = M(k, S, h));
          }),
          k
        );
      }
      function s(C, M) {
        if (C.type === "Feature") M(C, 0);
        else if (C.type === "FeatureCollection")
          for (
            var T = 0;
            T < C.features.length && M(C.features[T], T) !== !1;
            T++
          );
      }
      function o(C, M, T) {
        var k = T;
        return (
          s(C, function (S, h) {
            h === 0 && T === void 0 ? (k = S) : (k = M(k, S, h));
          }),
          k
        );
      }
      function l(C) {
        var M = [];
        return (
          i(C, function (T) {
            M.push(T);
          }),
          M
        );
      }
      function u(C, M) {
        var T,
          k,
          S,
          h,
          d,
          m,
          g,
          _,
          y,
          v,
          E = 0,
          B = C.type === "FeatureCollection",
          P = C.type === "Feature",
          D = B ? C.features.length : 1;
        for (T = 0; T < D; T++) {
          for (
            m = B ? C.features[T].geometry : P ? C.geometry : C,
              _ = B ? C.features[T].properties : P ? C.properties : {},
              y = B ? C.features[T].bbox : P ? C.bbox : void 0,
              v = B ? C.features[T].id : P ? C.id : void 0,
              g = m ? m.type === "GeometryCollection" : !1,
              d = g ? m.geometries.length : 1,
              S = 0;
            S < d;
            S++
          ) {
            if (((h = g ? m.geometries[S] : m), h === null)) {
              if (M(null, E, _, y, v) === !1) return !1;
              continue;
            }
            switch (h.type) {
              case "Point":
              case "LineString":
              case "MultiPoint":
              case "Polygon":
              case "MultiLineString":
              case "MultiPolygon": {
                if (M(h, E, _, y, v) === !1) return !1;
                break;
              }
              case "GeometryCollection": {
                for (k = 0; k < h.geometries.length; k++)
                  if (M(h.geometries[k], E, _, y, v) === !1) return !1;
                break;
              }
              default:
                throw new Error("Unknown Geometry Type");
            }
          }
          E++;
        }
      }
      function p(C, M, T) {
        var k = T;
        return (
          u(C, function (S, h, d, m, g) {
            h === 0 && T === void 0 ? (k = S) : (k = M(k, S, h, d, m, g));
          }),
          k
        );
      }
      function c(C, M) {
        u(C, function (T, k, S, h, d) {
          var m = T === null ? null : T.type;
          switch (m) {
            case null:
            case "Point":
            case "LineString":
            case "Polygon":
              return M(e.feature(T, S, { bbox: h, id: d }), k, 0) === !1
                ? !1
                : void 0;
          }
          var g;
          switch (m) {
            case "MultiPoint":
              g = "Point";
              break;
            case "MultiLineString":
              g = "LineString";
              break;
            case "MultiPolygon":
              g = "Polygon";
              break;
          }
          for (var _ = 0; _ < T.coordinates.length; _++) {
            var y = T.coordinates[_],
              v = { type: g, coordinates: y };
            if (M(e.feature(v, S), k, _) === !1) return !1;
          }
        });
      }
      function b(C, M, T) {
        var k = T;
        return (
          c(C, function (S, h, d) {
            h === 0 && d === 0 && T === void 0 ? (k = S) : (k = M(k, S, h, d));
          }),
          k
        );
      }
      function x(C, M) {
        c(C, function (T, k, S) {
          var h = 0;
          if (T.geometry) {
            var d = T.geometry.type;
            if (!(d === "Point" || d === "MultiPoint")) {
              var m,
                g = 0,
                _ = 0,
                y = 0;
              if (
                i(T, function (v, E, B, P, D) {
                  if (m === void 0 || k > g || P > _ || D > y) {
                    (m = v), (g = k), (_ = P), (y = D), (h = 0);
                    return;
                  }
                  var R = e.lineString([m, v], T.properties);
                  if (M(R, k, S, D, h) === !1) return !1;
                  h++, (m = v);
                }) === !1
              )
                return !1;
            }
          }
        });
      }
      function w(C, M, T) {
        var k = T,
          S = !1;
        return (
          x(C, function (h, d, m, g, _) {
            S === !1 && T === void 0 ? (k = h) : (k = M(k, h, d, m, g, _)),
              (S = !0);
          }),
          k
        );
      }
      function F(C, M) {
        if (!C) throw new Error("geojson is required");
        c(C, function (T, k, S) {
          if (T.geometry !== null) {
            var h = T.geometry.type,
              d = T.geometry.coordinates;
            switch (h) {
              case "LineString":
                if (M(T, k, S, 0, 0) === !1) return !1;
                break;
              case "Polygon":
                for (var m = 0; m < d.length; m++)
                  if (M(e.lineString(d[m], T.properties), k, S, m) === !1)
                    return !1;
                break;
            }
          }
        });
      }
      function O(C, M, T) {
        var k = T;
        return (
          F(C, function (S, h, d, m) {
            h === 0 && T === void 0 ? (k = S) : (k = M(k, S, h, d, m));
          }),
          k
        );
      }
      function I(C, M) {
        if (((M = M || {}), !e.isObject(M)))
          throw new Error("options is invalid");
        var T = M.featureIndex || 0,
          k = M.multiFeatureIndex || 0,
          S = M.geometryIndex || 0,
          h = M.segmentIndex || 0,
          d = M.properties,
          m;
        switch (C.type) {
          case "FeatureCollection":
            T < 0 && (T = C.features.length + T),
              (d = d || C.features[T].properties),
              (m = C.features[T].geometry);
            break;
          case "Feature":
            (d = d || C.properties), (m = C.geometry);
            break;
          case "Point":
          case "MultiPoint":
            return null;
          case "LineString":
          case "Polygon":
          case "MultiLineString":
          case "MultiPolygon":
            m = C;
            break;
          default:
            throw new Error("geojson is invalid");
        }
        if (m === null) return null;
        var g = m.coordinates;
        switch (m.type) {
          case "Point":
          case "MultiPoint":
            return null;
          case "LineString":
            return (
              h < 0 && (h = g.length + h - 1),
              e.lineString([g[h], g[h + 1]], d, M)
            );
          case "Polygon":
            return (
              S < 0 && (S = g.length + S),
              h < 0 && (h = g[S].length + h - 1),
              e.lineString([g[S][h], g[S][h + 1]], d, M)
            );
          case "MultiLineString":
            return (
              k < 0 && (k = g.length + k),
              h < 0 && (h = g[k].length + h - 1),
              e.lineString([g[k][h], g[k][h + 1]], d, M)
            );
          case "MultiPolygon":
            return (
              k < 0 && (k = g.length + k),
              S < 0 && (S = g[k].length + S),
              h < 0 && (h = g[k][S].length - h - 1),
              e.lineString([g[k][S][h], g[k][S][h + 1]], d, M)
            );
        }
        throw new Error("geojson is invalid");
      }
      function f(C, M) {
        if (((M = M || {}), !e.isObject(M)))
          throw new Error("options is invalid");
        var T = M.featureIndex || 0,
          k = M.multiFeatureIndex || 0,
          S = M.geometryIndex || 0,
          h = M.coordIndex || 0,
          d = M.properties,
          m;
        switch (C.type) {
          case "FeatureCollection":
            T < 0 && (T = C.features.length + T),
              (d = d || C.features[T].properties),
              (m = C.features[T].geometry);
            break;
          case "Feature":
            (d = d || C.properties), (m = C.geometry);
            break;
          case "Point":
          case "MultiPoint":
            return null;
          case "LineString":
          case "Polygon":
          case "MultiLineString":
          case "MultiPolygon":
            m = C;
            break;
          default:
            throw new Error("geojson is invalid");
        }
        if (m === null) return null;
        var g = m.coordinates;
        switch (m.type) {
          case "Point":
            return e.point(g, d, M);
          case "MultiPoint":
            return k < 0 && (k = g.length + k), e.point(g[k], d, M);
          case "LineString":
            return h < 0 && (h = g.length + h), e.point(g[h], d, M);
          case "Polygon":
            return (
              S < 0 && (S = g.length + S),
              h < 0 && (h = g[S].length + h),
              e.point(g[S][h], d, M)
            );
          case "MultiLineString":
            return (
              k < 0 && (k = g.length + k),
              h < 0 && (h = g[k].length + h),
              e.point(g[k][h], d, M)
            );
          case "MultiPolygon":
            return (
              k < 0 && (k = g.length + k),
              S < 0 && (S = g[k].length + S),
              h < 0 && (h = g[k][S].length - h),
              e.point(g[k][S][h], d, M)
            );
        }
        throw new Error("geojson is invalid");
      }
      (t.coordAll = l),
        (t.coordEach = i),
        (t.coordReduce = r),
        (t.featureEach = s),
        (t.featureReduce = o),
        (t.findPoint = f),
        (t.findSegment = I),
        (t.flattenEach = c),
        (t.flattenReduce = b),
        (t.geomEach = u),
        (t.geomReduce = p),
        (t.lineEach = F),
        (t.lineReduce = O),
        (t.propEach = n),
        (t.propReduce = a),
        (t.segmentEach = x),
        (t.segmentReduce = w);
    }),
    ts = A((t) => {
      Object.defineProperty(t, "__esModule", { value: !0 });
      var e = Sr();
      function i(r) {
        var n = [1 / 0, 1 / 0, -1 / 0, -1 / 0];
        return (
          e.coordEach(r, function (a) {
            n[0] > a[0] && (n[0] = a[0]),
              n[1] > a[1] && (n[1] = a[1]),
              n[2] < a[0] && (n[2] = a[0]),
              n[3] < a[1] && (n[3] = a[1]);
          }),
          n
        );
      }
      (i.default = i), (t.default = i);
    }),
    Tr = A((t, e) => {
      var i = Qa(),
        r = wr(),
        n = Sr(),
        a = ts().default,
        s = n.featureEach;
      n.coordEach, r.polygon;
      var o = r.featureCollection;
      function l(u) {
        var p = new i(u);
        return (
          (p.insert = function (c) {
            if (c.type !== "Feature") throw new Error("invalid feature");
            return (
              (c.bbox = c.bbox ? c.bbox : a(c)),
              i.prototype.insert.call(this, c)
            );
          }),
          (p.load = function (c) {
            var b = [];
            return (
              Array.isArray(c)
                ? c.forEach(function (x) {
                    if (x.type !== "Feature")
                      throw new Error("invalid features");
                    (x.bbox = x.bbox ? x.bbox : a(x)), b.push(x);
                  })
                : s(c, function (x) {
                    if (x.type !== "Feature")
                      throw new Error("invalid features");
                    (x.bbox = x.bbox ? x.bbox : a(x)), b.push(x);
                  }),
              i.prototype.load.call(this, b)
            );
          }),
          (p.remove = function (c, b) {
            if (c.type !== "Feature") throw new Error("invalid feature");
            return (
              (c.bbox = c.bbox ? c.bbox : a(c)),
              i.prototype.remove.call(this, c, b)
            );
          }),
          (p.clear = function () {
            return i.prototype.clear.call(this);
          }),
          (p.search = function (c) {
            var b = i.prototype.search.call(this, this.toBBox(c));
            return o(b);
          }),
          (p.collides = function (c) {
            return i.prototype.collides.call(this, this.toBBox(c));
          }),
          (p.all = function () {
            var c = i.prototype.all.call(this);
            return o(c);
          }),
          (p.toJSON = function () {
            return i.prototype.toJSON.call(this);
          }),
          (p.fromJSON = function (c) {
            return i.prototype.fromJSON.call(this, c);
          }),
          (p.toBBox = function (c) {
            var b;
            if (c.bbox) b = c.bbox;
            else if (Array.isArray(c) && c.length === 4) b = c;
            else if (Array.isArray(c) && c.length === 6)
              b = [c[0], c[1], c[3], c[4]];
            else if (c.type === "Feature") b = a(c);
            else if (c.type === "FeatureCollection") b = a(c);
            else throw new Error("invalid geojson");
            return { minX: b[0], minY: b[1], maxX: b[2], maxY: b[3] };
          }),
          p
        );
      }
      (e.exports = l), (e.exports.default = l);
    }),
    es = A((t, e) => {
      var i = "__lodash_hash_undefined__";
      function r(n) {
        return this.__data__.set(n, i), this;
      }
      e.exports = r;
    }),
    is = A((t, e) => {
      function i(r) {
        return this.__data__.has(r);
      }
      e.exports = i;
    }),
    rs = A((t, e) => {
      var i = di(),
        r = es(),
        n = is();
      function a(s) {
        var o = -1,
          l = s == null ? 0 : s.length;
        for (this.__data__ = new i(); ++o < l; ) this.add(s[o]);
      }
      (a.prototype.add = a.prototype.push = r),
        (a.prototype.has = n),
        (e.exports = a);
    }),
    ns = A((t, e) => {
      function i(r, n, a, s) {
        for (var o = r.length, l = a + (s ? 1 : -1); s ? l-- : ++l < o; )
          if (n(r[l], l, r)) return l;
        return -1;
      }
      e.exports = i;
    }),
    as = A((t, e) => {
      function i(r) {
        return r !== r;
      }
      e.exports = i;
    }),
    ss = A((t, e) => {
      function i(r, n, a) {
        for (var s = a - 1, o = r.length; ++s < o; ) if (r[s] === n) return s;
        return -1;
      }
      e.exports = i;
    }),
    os = A((t, e) => {
      var i = ns(),
        r = as(),
        n = ss();
      function a(s, o, l) {
        return o === o ? n(s, o, l) : i(s, r, l);
      }
      e.exports = a;
    }),
    ls = A((t, e) => {
      var i = os();
      function r(n, a) {
        var s = n == null ? 0 : n.length;
        return !!s && i(n, a, 0) > -1;
      }
      e.exports = r;
    }),
    us = A((t, e) => {
      function i(r, n, a) {
        for (var s = -1, o = r == null ? 0 : r.length; ++s < o; )
          if (a(n, r[s])) return !0;
        return !1;
      }
      e.exports = i;
    }),
    hs = A((t, e) => {
      function i(r, n) {
        return r.has(n);
      }
      e.exports = i;
    }),
    ps = A((t, e) => {
      var i = rs(),
        r = ls(),
        n = us(),
        a = vi(),
        s = Re(),
        o = hs(),
        l = Math.min;
      function u(p, c, b) {
        for (
          var x = b ? n : r,
            w = p[0].length,
            F = p.length,
            O = F,
            I = Array(F),
            f = 1 / 0,
            C = [];
          O--;

        ) {
          var M = p[O];
          O && c && (M = a(M, s(c))),
            (f = l(M.length, f)),
            (I[O] =
              !b && (c || (w >= 120 && M.length >= 120))
                ? new i(O && M)
                : void 0);
        }
        M = p[0];
        var T = -1,
          k = I[0];
        t: for (; ++T < w && C.length < f; ) {
          var S = M[T],
            h = c ? c(S) : S;
          if (((S = b || S !== 0 ? S : 0), !(k ? o(k, h) : x(C, h, b)))) {
            for (O = F; --O; ) {
              var d = I[O];
              if (!(d ? o(d, h) : x(p[O], h, b))) continue t;
            }
            k && k.push(h), C.push(S);
          }
        }
        return C;
      }
      e.exports = u;
    }),
    cs = A((t, e) => {
      var i = br();
      function r(n) {
        return i(n) ? n : [];
      }
      e.exports = r;
    }),
    ds = A((t, e) => {
      function i(r) {
        var n = r == null ? 0 : r.length;
        return n ? r[n - 1] : void 0;
      }
      e.exports = i;
    }),
    gs = A((t, e) => {
      var i = vi(),
        r = ps(),
        n = Er(),
        a = cs(),
        s = ds(),
        o = n(function (l) {
          var u = s(l),
            p = i(l, a);
          return (
            (u = typeof u == "function" ? u : void 0),
            u && p.pop(),
            p.length && p[0] === l[0] ? r(p, void 0, u) : []
          );
        });
      e.exports = o;
    }),
    _s = A((t, e) => {
      var i = bi(),
        r = xr(),
        n = Ci(),
        a = St(),
        s = Br();
      function o(l, u, p, c) {
        if (!a(l)) return l;
        u = r(u, l);
        for (
          var b = -1, x = u.length, w = x - 1, F = l;
          F != null && ++b < x;

        ) {
          var O = s(u[b]),
            I = p;
          if (O === "__proto__" || O === "constructor" || O === "prototype")
            return l;
          if (b != w) {
            var f = F[O];
            (I = c ? c(f, O, F) : void 0),
              I === void 0 && (I = a(f) ? f : n(u[b + 1]) ? [] : {});
          }
          i(F, O, I), (F = F[O]);
        }
        return l;
      }
      e.exports = o;
    }),
    ms = A((t, e) => {
      var i = _s();
      function r(n, a, s) {
        return n == null ? n : i(n, a, s);
      }
      e.exports = r;
    }),
    fs = A((t, e) => {
      function i(r, n) {
        for (
          var a = -1, s = r == null ? 0 : r.length;
          ++a < s && n(r[a], a, r) !== !1;

        );
        return r;
      }
      e.exports = i;
    }),
    ys = A((t, e) => {
      var i = mr(),
        r = i(Object.keys, Object);
      e.exports = r;
    }),
    Ls = A((t, e) => {
      var i = fi(),
        r = ys(),
        n = Object.prototype,
        a = n.hasOwnProperty;
      function s(o) {
        if (!i(o)) return r(o);
        var l = [];
        for (var u in Object(o))
          a.call(o, u) && u != "constructor" && l.push(u);
        return l;
      }
      e.exports = s;
    }),
    ki = A((t, e) => {
      var i = vr(),
        r = Ls(),
        n = Oe();
      function a(s) {
        return n(s) ? i(s) : r(s);
      }
      e.exports = a;
    }),
    bs = A((t, e) => {
      var i = he(),
        r = ki();
      function n(a, s) {
        return a && i(s, r(s), a);
      }
      e.exports = n;
    }),
    Cs = A((t, e) => {
      var i = he(),
        r = pe();
      function n(a, s) {
        return a && i(s, r(s), a);
      }
      e.exports = n;
    }),
    Ms = A((t, e) => {
      function i(r, n) {
        for (
          var a = -1, s = r == null ? 0 : r.length, o = 0, l = [];
          ++a < s;

        ) {
          var u = r[a];
          n(u, a, r) && (l[o++] = u);
        }
        return l;
      }
      e.exports = i;
    }),
    Pr = A((t, e) => {
      function i() {
        return [];
      }
      e.exports = i;
    }),
    Ei = A((t, e) => {
      var i = Ms(),
        r = Pr(),
        n = Object.prototype,
        a = n.propertyIsEnumerable,
        s = Object.getOwnPropertySymbols,
        o = s
          ? function (l) {
              return l == null
                ? []
                : ((l = Object(l)),
                  i(s(l), function (u) {
                    return a.call(l, u);
                  }));
            }
          : r;
      e.exports = o;
    }),
    vs = A((t, e) => {
      var i = he(),
        r = Ei();
      function n(a, s) {
        return i(a, r(a), s);
      }
      e.exports = n;
    }),
    Dr = A((t, e) => {
      function i(r, n) {
        for (var a = -1, s = n.length, o = r.length; ++a < s; ) r[o + a] = n[a];
        return r;
      }
      e.exports = i;
    }),
    Ar = A((t, e) => {
      var i = Dr(),
        r = mi(),
        n = Ei(),
        a = Pr(),
        s = Object.getOwnPropertySymbols,
        o = s
          ? function (l) {
              for (var u = []; l; ) i(u, n(l)), (l = r(l));
              return u;
            }
          : a;
      e.exports = o;
    }),
    ks = A((t, e) => {
      var i = he(),
        r = Ar();
      function n(a, s) {
        return i(a, r(a), s);
      }
      e.exports = n;
    }),
    Fr = A((t, e) => {
      var i = Dr(),
        r = Vt();
      function n(a, s, o) {
        var l = s(a);
        return r(a) ? l : i(l, o(a));
      }
      e.exports = n;
    }),
    Es = A((t, e) => {
      var i = Fr(),
        r = Ei(),
        n = ki();
      function a(s) {
        return i(s, n, r);
      }
      e.exports = a;
    }),
    xs = A((t, e) => {
      var i = Fr(),
        r = Ar(),
        n = pe();
      function a(s) {
        return i(s, n, r);
      }
      e.exports = a;
    }),
    Bs = A((t, e) => {
      var i = zt(),
        r = Mt(),
        n = i(r, "DataView");
      e.exports = n;
    }),
    ws = A((t, e) => {
      var i = zt(),
        r = Mt(),
        n = i(r, "Promise");
      e.exports = n;
    }),
    Ss = A((t, e) => {
      var i = zt(),
        r = Mt(),
        n = i(r, "Set");
      e.exports = n;
    }),
    Ts = A((t, e) => {
      var i = zt(),
        r = Mt(),
        n = i(r, "WeakMap");
      e.exports = n;
    }),
    xi = A((t, e) => {
      var i = Bs(),
        r = ci(),
        n = ws(),
        a = Ss(),
        s = Ts(),
        o = Zt(),
        l = ur(),
        u = "[object Map]",
        p = "[object Object]",
        c = "[object Promise]",
        b = "[object Set]",
        x = "[object WeakMap]",
        w = "[object DataView]",
        F = l(i),
        O = l(r),
        I = l(n),
        f = l(a),
        C = l(s),
        M = o;
      ((i && M(new i(new ArrayBuffer(1))) != w) ||
        (r && M(new r()) != u) ||
        (n && M(n.resolve()) != c) ||
        (a && M(new a()) != b) ||
        (s && M(new s()) != x)) &&
        (M = function (T) {
          var k = o(T),
            S = k == p ? T.constructor : void 0,
            h = S ? l(S) : "";
          if (h)
            switch (h) {
              case F:
                return w;
              case O:
                return u;
              case I:
                return c;
              case f:
                return b;
              case C:
                return x;
            }
          return k;
        }),
        (e.exports = M);
    }),
    Ps = A((t, e) => {
      var i = Object.prototype,
        r = i.hasOwnProperty;
      function n(a) {
        var s = a.length,
          o = new a.constructor(s);
        return (
          s &&
            typeof a[0] == "string" &&
            r.call(a, "index") &&
            ((o.index = a.index), (o.input = a.input)),
          o
        );
      }
      e.exports = n;
    }),
    Ds = A((t, e) => {
      var i = _i();
      function r(n, a) {
        var s = a ? i(n.buffer) : n.buffer;
        return new n.constructor(s, n.byteOffset, n.byteLength);
      }
      e.exports = r;
    }),
    As = A((t, e) => {
      var i = /\w*$/;
      function r(n) {
        var a = new n.constructor(n.source, i.exec(n));
        return (a.lastIndex = n.lastIndex), a;
      }
      e.exports = r;
    }),
    Fs = A((t, e) => {
      var i = De(),
        r = i ? i.prototype : void 0,
        n = r ? r.valueOf : void 0;
      function a(s) {
        return n ? Object(n.call(s)) : {};
      }
      e.exports = a;
    }),
    Os = A((t, e) => {
      var i = _i(),
        r = Ds(),
        n = As(),
        a = Fs(),
        s = gr(),
        o = "[object Boolean]",
        l = "[object Date]",
        u = "[object Map]",
        p = "[object Number]",
        c = "[object RegExp]",
        b = "[object Set]",
        x = "[object String]",
        w = "[object Symbol]",
        F = "[object ArrayBuffer]",
        O = "[object DataView]",
        I = "[object Float32Array]",
        f = "[object Float64Array]",
        C = "[object Int8Array]",
        M = "[object Int16Array]",
        T = "[object Int32Array]",
        k = "[object Uint8Array]",
        S = "[object Uint8ClampedArray]",
        h = "[object Uint16Array]",
        d = "[object Uint32Array]";
      function m(g, _, y) {
        var v = g.constructor;
        switch (_) {
          case F:
            return i(g);
          case o:
          case l:
            return new v(+g);
          case O:
            return r(g, y);
          case I:
          case f:
          case C:
          case M:
          case T:
          case k:
          case S:
          case h:
          case d:
            return s(g, y);
          case u:
            return new v();
          case p:
          case x:
            return new v(g);
          case c:
            return n(g);
          case b:
            return new v();
          case w:
            return a(g);
        }
      }
      e.exports = m;
    }),
    Rs = A((t, e) => {
      var i = xi(),
        r = At(),
        n = "[object Map]";
      function a(s) {
        return r(s) && i(s) == n;
      }
      e.exports = a;
    }),
    Is = A((t, e) => {
      var i = Rs(),
        r = Re(),
        n = Li(),
        a = n && n.isMap,
        s = a ? r(a) : i;
      e.exports = s;
    }),
    Gs = A((t, e) => {
      var i = xi(),
        r = At(),
        n = "[object Set]";
      function a(s) {
        return r(s) && i(s) == n;
      }
      e.exports = a;
    }),
    Ns = A((t, e) => {
      var i = Gs(),
        r = Re(),
        n = Li(),
        a = n && n.isSet,
        s = a ? r(a) : i;
      e.exports = s;
    }),
    js = A((t, e) => {
      var i = hr(),
        r = fs(),
        n = bi(),
        a = bs(),
        s = Cs(),
        o = dr(),
        l = _r(),
        u = vs(),
        p = ks(),
        c = Es(),
        b = xs(),
        x = xi(),
        w = Ps(),
        F = Os(),
        O = fr(),
        I = Vt(),
        f = yi(),
        C = Is(),
        M = St(),
        T = Ns(),
        k = ki(),
        S = pe(),
        h = 1,
        d = 2,
        m = 4,
        g = "[object Arguments]",
        _ = "[object Array]",
        y = "[object Boolean]",
        v = "[object Date]",
        E = "[object Error]",
        B = "[object Function]",
        P = "[object GeneratorFunction]",
        D = "[object Map]",
        R = "[object Number]",
        G = "[object Object]",
        j = "[object RegExp]",
        U = "[object Set]",
        q = "[object String]",
        H = "[object Symbol]",
        K = "[object WeakMap]",
        J = "[object ArrayBuffer]",
        it = "[object DataView]",
        ae = "[object Float32Array]",
        xe = "[object Float64Array]",
        Be = "[object Int8Array]",
        _t = "[object Int16Array]",
        Jt = "[object Int32Array]",
        lt = "[object Uint8Array]",
        nt = "[object Uint8ClampedArray]",
        X = "[object Uint16Array]",
        Ah = "[object Uint32Array]",
        Y = {};
      (Y[g] =
        Y[_] =
        Y[J] =
        Y[it] =
        Y[y] =
        Y[v] =
        Y[ae] =
        Y[xe] =
        Y[Be] =
        Y[_t] =
        Y[Jt] =
        Y[D] =
        Y[R] =
        Y[G] =
        Y[j] =
        Y[U] =
        Y[q] =
        Y[H] =
        Y[lt] =
        Y[nt] =
        Y[X] =
        Y[Ah] =
          !0),
        (Y[E] = Y[B] = Y[K] = !1);
      function ai(Z, se, oe, Fh, si, Gt) {
        var ut,
          oi = se & h,
          li = se & d,
          Oh = se & m;
        if ((oe && (ut = si ? oe(Z, Fh, si, Gt) : oe(Z)), ut !== void 0))
          return ut;
        if (!M(Z)) return Z;
        var Vn = I(Z);
        if (Vn) {
          if (((ut = w(Z)), !oi)) return l(Z, ut);
        } else {
          var le = x(Z),
            Kn = le == B || le == P;
          if (f(Z)) return o(Z, oi);
          if (le == G || le == g || (Kn && !si)) {
            if (((ut = li || Kn ? {} : O(Z)), !oi))
              return li ? p(Z, s(ut, Z)) : u(Z, a(ut, Z));
          } else {
            if (!Y[le]) return si ? Z : {};
            ut = F(Z, le, oi);
          }
        }
        Gt || (Gt = new i());
        var qn = Gt.get(Z);
        if (qn) return qn;
        Gt.set(Z, ut),
          T(Z)
            ? Z.forEach(function (Nt) {
                ut.add(ai(Nt, se, oe, Nt, Z, Gt));
              })
            : C(Z) &&
              Z.forEach(function (Nt, $t) {
                ut.set($t, ai(Nt, se, oe, $t, Z, Gt));
              });
        var Rh = Oh ? (li ? b : c) : li ? S : k,
          Hn = Vn ? void 0 : Rh(Z);
        return (
          r(Hn || Z, function (Nt, $t) {
            Hn && (($t = Nt), (Nt = Z[$t])),
              n(ut, $t, ai(Nt, se, oe, $t, Z, Gt));
          }),
          ut
        );
      }
      e.exports = ai;
    }),
    Or = A((t, e) => {
      var i = js(),
        r = 1,
        n = 4;
      function a(s) {
        return i(s, r | n);
      }
      e.exports = a;
    });
  (Array.prototype.findIndex =
    Array.prototype.findIndex ||
    function (t) {
      if (this === null)
        throw new TypeError(
          "Array.prototype.findIndex called on null or undefined"
        );
      if (typeof t != "function")
        throw new TypeError("callback must be a function");
      for (
        var e = Object(this), i = e.length >>> 0, r = arguments[1], n = 0;
        n < i;
        n++
      )
        if (t.call(r, e[n], n, e)) return n;
      return -1;
    }),
    (Array.prototype.find =
      Array.prototype.find ||
      function (t) {
        if (this === null)
          throw new TypeError(
            "Array.prototype.find called on null or undefined"
          );
        if (typeof t != "function")
          throw new TypeError("callback must be a function");
        for (
          var e = Object(this), i = e.length >>> 0, r = arguments[1], n = 0;
          n < i;
          n++
        ) {
          var a = e[n];
          if (t.call(r, a, n, e)) return a;
        }
      }),
    typeof Object.assign != "function" &&
      (Object.assign = function (t) {
        if (t == null)
          throw new TypeError("Cannot convert undefined or null to object");
        t = Object(t);
        for (var e = 1; e < arguments.length; e++) {
          var i = arguments[e];
          if (i != null)
            for (var r in i)
              Object.prototype.hasOwnProperty.call(i, r) && (t[r] = i[r]);
        }
        return t;
      }),
    (function (t) {
      t.forEach(function (e) {
        e.hasOwnProperty("remove") ||
          Object.defineProperty(e, "remove", {
            configurable: !0,
            enumerable: !0,
            writable: !0,
            value: function () {
              this.parentNode.removeChild(this);
            },
          });
      });
    })([Element.prototype, CharacterData.prototype, DocumentType.prototype]),
    Array.prototype.includes ||
      Object.defineProperty(Array.prototype, "includes", {
        value: function (t, e) {
          if (this == null)
            throw new TypeError('"this" is null or not defined');
          var i = Object(this),
            r = i.length >>> 0;
          if (r === 0) return !1;
          var n = e | 0,
            a = Math.max(n >= 0 ? n : r - Math.abs(n), 0);
          function s(o, l) {
            return (
              o === l ||
              (typeof o == "number" &&
                typeof l == "number" &&
                isNaN(o) &&
                isNaN(l))
            );
          }
          for (; a < r; ) {
            if (s(i[a], t)) return !0;
            a++;
          }
          return !1;
        },
      });
  var Us = {
      name: "@geoman-io/leaflet-geoman-pro",
      version: "2.13.0",
      description:
        "A Leaflet Plugin For Editing Geometry Layers in Leaflet 1.0",
      keywords: [
        "leaflet",
        "geoman",
        "polygon management",
        "geometry editing",
        "map data",
        "map overlay",
        "polygon",
        "geojson",
        "leaflet-draw",
        "data-field-geojson",
        "ui-leaflet-draw",
      ],
      files: ["dist"],
      main: "dist/leaflet-geoman.js",
      types: "dist/leaflet-geoman.d.ts",
      dependencies: {
        "@turf/area": "^6.5.0",
        "@turf/boolean-contains": "^6.5.0",
        "@turf/boolean-intersects": "^7.1.0",
        "@turf/boolean-overlap": "^7.1.0",
        "@turf/boolean-point-in-polygon": "^7.1.0",
        "@turf/flatten": "^5.1.5",
        "@turf/kinks": "^6.5.0",
        "@turf/line-intersect": "^6.5.0",
        "@turf/line-split": "^6.5.0",
        lodash: "4.17.21",
        "polyclip-ts": "^0.16.5",
        "sweepline-intersections": "^1.5.0",
      },
      devDependencies: {
        "@types/leaflet": "^1.9.12",
        "cross-env": "^7.0.3",
        cypress: "^13.11.0",
        esbuild: "^0.20.2",
        eslint: "8.56.0",
        "eslint-config-airbnb-base": "15.0.0",
        "eslint-config-prettier": "9.1.0",
        "eslint-plugin-cypress": "2.15.1",
        "eslint-plugin-import": "2.29.1",
        husky: "^9.0.11",
        leaflet: "1.9.3",
        "lint-staged": "^15.2.5",
        prettier: "3.2.4",
        "prosthetic-hand": "1.3.1",
        "ts-node": "^10.9.2",
      },
      peerDependencies: { leaflet: "^1.2.0" },
      scripts: {
        start: "pnpm run dev",
        dev: "cross-env DEV=true ts-node bundle.mjs",
        build: "ts-node bundle.mjs",
        test: "cypress run --browser chrome",
        cypress: "cypress open",
        prepare: "pnpm run build && husky",
        "eslint-check":
          "eslint --print-config . | eslint-config-prettier-check",
        eslint: 'eslint "{src,demo}/**/*.js" --fix ',
        prettier:
          'prettier --write "{src,demo}/**/*.{js,css}" --log-level=warn',
        lint: "pnpm run eslint && pnpm run prettier",
      },
      repository: {
        type: "git",
        url: "git://github.com/geoman-io/leaflet-geoman.git",
      },
      author: {
        name: "Geoman.io",
        email: "sales@geoman.io",
        url: "http://geoman.io",
      },
      license: "GPL-3.0-only",
      bugs: { url: "https://github.com/geoman-io/leaflet-geoman/issues" },
      homepage: "https://geoman.io",
      prettier: {
        trailingComma: "es5",
        tabWidth: 2,
        semi: !0,
        singleQuote: !0,
      },
      "lint-staged": {
        "*.js": 'eslint "{src,demo}/**/*.js" --fix',
        "*.{js,css,md}": 'prettier --write "{src,demo}/**/*.{js,css}"',
      },
      publishConfig: { registry: "https://npm.geoman.io" },
    },
    Rr = Q(Ie()),
    zs = {
      tooltips: {
        placeMarker: "Click to place marker",
        firstVertex: "Click to place first vertex",
        continueLine: "Click to continue drawing",
        finishLine: "Click any existing marker to finish",
        finishPoly: "Click first marker to finish",
        finishRect: "Click to finish",
        startCircle: "Click to place circle center",
        finishCircle: "Click to finish circle",
        placeCircleMarker: "Click to place circle marker",
        placeText: "Click to place text",
        selectFirstLayerFor: "Select first layer for {action}",
        selectSecondLayerFor: "Select second layer for {action}",
        "freehand-start": "Press and hold to draw",
        "lasso-start": "Hold and drag to select an area.",
        placeCustomShape: "Click to place shape",
      },
      actions: {
        finish: "Finish",
        cancel: "Cancel",
        removeLastVertex: "Remove Last Vertex",
        reset: "Reset",
        clear: "Clear",
      },
      buttonTitles: {
        drawMarkerButton: "Draw Marker",
        drawPolyButton: "Draw Polygons",
        drawLineButton: "Draw Polyline",
        drawCircleButton: "Draw Circle",
        drawRectButton: "Draw Rectangle",
        editButton: "Edit Layers",
        dragButton: "Drag Layers",
        cutButton: "Cut Layers",
        deleteButton: "Remove Layers",
        drawCircleMarkerButton: "Draw Circle Marker",
        snappingButton: "Snap dragged marker to other layers and vertices",
        pinningButton: "Pin shared vertices together",
        rotateButton: "Rotate Layers",
        drawTextButton: "Draw Text",
        scaleButton: "Scale Layers",
        autoTracingButton: "Auto trace Line",
        snapGuidesButton: "Show SnapGuides",
        unionButton: "Union layers",
        differenceButton: "Subtract layers",
        sendToBackButton: "Send layer to back",
        bringToFrontButton: "Bring layer to front",
        copyLayerButton: "Copy Layer",
        splitButton: "Split Layer",
        lineSimplificationButton: "Remove multiple vertices at once",
        lassoButton: "Lasso Select",
        freeHandButton: "Freehand Draw",
        customShapeButton: "Draw custom Shape",
      },
      measurements: {
        totalLength: "Length",
        segmentLength: "Segment length",
        area: "Area",
        radius: "Radius",
        perimeter: "Perimeter",
        height: "Height",
        width: "Width",
        coordinates: "Position",
        coordinatesMarker: "Position Marker",
      },
    },
    Vs = {
      tooltips: {
        placeMarker: "Platziere den Marker mit Klick",
        firstVertex: "Platziere den ersten Marker mit Klick",
        continueLine: "Klicke, um weiter zu zeichnen",
        finishLine: "Beende mit Klick auf existierenden Marker",
        finishPoly: "Beende mit Klick auf ersten Marker",
        finishRect: "Beende mit Klick",
        startCircle: "Platziere das Kreiszentrum mit Klick",
        finishCircle: "Beende den Kreis mit Klick",
        placeCircleMarker: "Platziere den Kreismarker mit Klick",
        placeText: "Platziere den Text mit Klick",
      },
      actions: {
        finish: "Beenden",
        cancel: "Abbrechen",
        removeLastVertex: "Letzten Vertex löschen",
      },
      buttonTitles: {
        drawMarkerButton: "Marker zeichnen",
        drawPolyButton: "Polygon zeichnen",
        drawLineButton: "Polyline zeichnen",
        drawCircleButton: "Kreis zeichnen",
        drawRectButton: "Rechteck zeichnen",
        editButton: "Layer editieren",
        dragButton: "Layer bewegen",
        cutButton: "Layer schneiden",
        deleteButton: "Layer löschen",
        drawCircleMarkerButton: "Kreismarker zeichnen",
        snappingButton: "Bewegter Layer an andere Layer oder Vertexe einhacken",
        pinningButton: "Vertexe an der gleichen Position verknüpfen",
        rotateButton: "Layer drehen",
        drawTextButton: "Text zeichnen",
        scaleButton: "Layer skalieren",
        autoTracingButton: "Linie automatisch nachzeichen",
        snapGuidesButton: "Snap Hilfe anzeigen",
      },
      measurements: {
        totalLength: "Länge",
        segmentLength: "Segment Länge",
        area: "Fläche",
        radius: "Radius",
        perimeter: "Umfang",
        height: "Höhe",
        width: "Breite",
        coordinates: "Position",
        coordinatesMarker: "Position Marker",
      },
    },
    Ks = {
      tooltips: {
        placeMarker: "Clicca per posizionare un Marker",
        firstVertex: "Clicca per posizionare il primo vertice",
        continueLine: "Clicca per continuare a disegnare",
        finishLine: "Clicca qualsiasi marker esistente per terminare",
        finishPoly: "Clicca il primo marker per terminare",
        finishRect: "Clicca per terminare",
        startCircle: "Clicca per posizionare il punto centrale del cerchio",
        finishCircle: "Clicca per terminare il cerchio",
        placeCircleMarker: "Clicca per posizionare un Marker del cherchio",
      },
      actions: {
        finish: "Termina",
        cancel: "Annulla",
        removeLastVertex: "Rimuovi l'ultimo vertice",
      },
      buttonTitles: {
        drawMarkerButton: "Disegna Marker",
        drawPolyButton: "Disegna Poligoni",
        drawLineButton: "Disegna Polilinea",
        drawCircleButton: "Disegna Cerchio",
        drawRectButton: "Disegna Rettangolo",
        editButton: "Modifica Livelli",
        dragButton: "Sposta Livelli",
        cutButton: "Ritaglia Livelli",
        deleteButton: "Elimina Livelli",
        drawCircleMarkerButton: "Disegna Marker del Cerchio",
        snappingButton:
          "Snap ha trascinato il pennarello su altri strati e vertici",
        pinningButton: "Pin condiviso vertici insieme",
        rotateButton: "Ruota livello",
      },
      measurements: {
        totalLength: "Lunghezza",
        segmentLength: "Lunghezza del segmento",
        area: "Area",
        radius: "Raggio",
        perimeter: "Perimetro",
        height: "Altezza",
        width: "Larghezza",
        coordinates: "Posizione",
        coordinatesMarker: "Marcatore di posizione",
      },
    },
    qs = {
      tooltips: {
        placeMarker: "Klik untuk menempatkan marker",
        firstVertex: "Klik untuk menempatkan vertex pertama",
        continueLine: "Klik untuk meneruskan digitasi",
        finishLine: "Klik pada sembarang marker yang ada untuk mengakhiri",
        finishPoly: "Klik marker pertama untuk mengakhiri",
        finishRect: "Klik untuk mengakhiri",
        startCircle: "Klik untuk menempatkan titik pusat lingkaran",
        finishCircle: "Klik untuk mengakhiri lingkaran",
        placeCircleMarker: "Klik untuk menempatkan penanda lingkarann",
      },
      actions: {
        finish: "Selesai",
        cancel: "Batal",
        removeLastVertex: "Hilangkan Vertex Terakhir",
      },
      buttonTitles: {
        drawMarkerButton: "Digitasi Marker",
        drawPolyButton: "Digitasi Polygon",
        drawLineButton: "Digitasi Polyline",
        drawCircleButton: "Digitasi Lingkaran",
        drawRectButton: "Digitasi Segi Empat",
        editButton: "Edit Layer",
        dragButton: "Geser Layer",
        cutButton: "Potong Layer",
        deleteButton: "Hilangkan Layer",
        drawCircleMarkerButton: "Digitasi Penanda Lingkaran",
        snappingButton:
          "Jepretkan penanda yang ditarik ke lapisan dan simpul lain",
        pinningButton: "Sematkan simpul bersama bersama",
        rotateButton: "Putar lapisan",
      },
      measurements: {
        totalLength: "Panjang",
        segmentLength: "Panjang segmen",
        area: "Area",
        radius: "Radius",
        perimeter: "Keliling",
        height: "Tinggi",
        width: "Lebar",
        coordinates: "Posisi",
        coordinatesMarker: "Penanda Posisi",
      },
    },
    Hs = {
      tooltips: {
        placeMarker: "Adaugă un punct",
        firstVertex: "Apasă aici pentru a adăuga primul Vertex",
        continueLine: "Apasă aici pentru a continua desenul",
        finishLine: "Apasă pe orice obiect pentru a finisa desenul",
        finishPoly: "Apasă pe primul obiect pentru a finisa",
        finishRect: "Apasă pentru a finisa",
        startCircle: "Apasă pentru a desena un cerc",
        finishCircle: "Apasă pentru a finisa un cerc",
        placeCircleMarker: "Adaugă un punct",
      },
      actions: {
        finish: "Termină",
        cancel: "Anulează",
        removeLastVertex: "Șterge ultimul Vertex",
      },
      buttonTitles: {
        drawMarkerButton: "Adaugă o bulină",
        drawPolyButton: "Desenează un poligon",
        drawLineButton: "Desenează o linie",
        drawCircleButton: "Desenează un cerc",
        drawRectButton: "Desenează un dreptunghi",
        editButton: "Editează straturile",
        dragButton: "Mută straturile",
        cutButton: "Taie straturile",
        deleteButton: "Șterge straturile",
        drawCircleMarkerButton: "Desenează marcatorul cercului",
        snappingButton: "Fixați marcatorul glisat pe alte straturi și vârfuri",
        pinningButton: "Fixați vârfurile partajate împreună",
        rotateButton: "Rotiți stratul",
      },
      measurements: {
        totalLength: "Lungime",
        segmentLength: "Lungime segment",
        area: "Arie",
        radius: "Raza",
        perimeter: "Perimetru",
        height: "Înălțime",
        width: "Lățime",
        coordinates: "Poziție",
        coordinatesMarker: "Marcator poziție",
      },
    },
    Js = {
      tooltips: {
        placeMarker: "Нажмите, чтобы нанести маркер",
        firstVertex: "Нажмите, чтобы нанести первый объект",
        continueLine: "Нажмите, чтобы продолжить рисование",
        finishLine: "Нажмите любой существующий маркер для завершения",
        finishPoly: "Выберите первую точку, чтобы закончить",
        finishRect: "Нажмите, чтобы закончить",
        startCircle: "Нажмите, чтобы добавить центр круга",
        finishCircle: "Нажмите, чтобы задать радиус",
        placeCircleMarker: "Нажмите, чтобы нанести круговой маркер",
      },
      actions: {
        finish: "Завершить",
        cancel: "Отменить",
        removeLastVertex: "Отменить последнее действие",
      },
      buttonTitles: {
        drawMarkerButton: "Добавить маркер",
        drawPolyButton: "Рисовать полигон",
        drawLineButton: "Рисовать кривую",
        drawCircleButton: "Рисовать круг",
        drawRectButton: "Рисовать прямоугольник",
        editButton: "Редактировать слой",
        dragButton: "Перенести слой",
        cutButton: "Вырезать слой",
        deleteButton: "Удалить слой",
        drawCircleMarkerButton: "Добавить круговой маркер",
        snappingButton:
          "Привязать перетаскиваемый маркер к другим слоям и вершинам",
        pinningButton: "Связать общие точки вместе",
        rotateButton: "Поворот слоя",
      },
      measurements: {
        totalLength: "Длина",
        segmentLength: "Длина сегмента",
        area: "Площадь",
        radius: "Радиус",
        perimeter: "Периметр",
        height: "Высота",
        width: "Ширина",
        coordinates: "Позиция",
        coordinatesMarker: "Маркер позиции",
      },
    },
    $s = {
      tooltips: {
        placeMarker: "Presiona para colocar un marcador",
        firstVertex: "Presiona para colocar el primer vértice",
        continueLine: "Presiona para continuar dibujando",
        finishLine: "Presiona cualquier marcador existente para finalizar",
        finishPoly: "Presiona el primer marcador para finalizar",
        finishRect: "Presiona para finalizar",
        startCircle: "Presiona para colocar el centro del círculo",
        finishCircle: "Presiona para finalizar el círculo",
        placeCircleMarker: "Presiona para colocar un marcador de círculo",
      },
      actions: {
        finish: "Finalizar",
        cancel: "Cancelar",
        removeLastVertex: "Eliminar último vértice",
      },
      buttonTitles: {
        drawMarkerButton: "Dibujar Marcador",
        drawPolyButton: "Dibujar Polígono",
        drawLineButton: "Dibujar Línea",
        drawCircleButton: "Dibujar Círculo",
        drawRectButton: "Dibujar Rectángulo",
        editButton: "Editar Capas",
        dragButton: "Arrastrar Capas",
        cutButton: "Cortar Capas",
        deleteButton: "Eliminar Capas",
        drawCircleMarkerButton: "Dibujar Marcador de Círculo",
        snappingButton:
          "El marcador de Snap arrastrado a otras capas y vértices",
        pinningButton: "Fijar juntos los vértices compartidos",
        rotateButton: "Rotar capa",
      },
      measurements: {
        totalLength: "Longitud",
        segmentLength: "Longitud de segmento",
        area: "Área",
        radius: "Radio",
        perimeter: "Perímetro",
        height: "Altura",
        width: "Ancho",
        coordinates: "Posición",
        coordinatesMarker: "Marcador de posición",
      },
    },
    Zs = {
      tooltips: {
        placeMarker: "Klik om een marker te plaatsen",
        firstVertex: "Klik om het eerste punt te plaatsen",
        continueLine: "Klik om te blijven tekenen",
        finishLine: "Klik op een bestaand punt om te beëindigen",
        finishPoly: "Klik op het eerst punt om te beëindigen",
        finishRect: "Klik om te beëindigen",
        startCircle: "Klik om het middelpunt te plaatsen",
        finishCircle: "Klik om de cirkel te beëindigen",
        placeCircleMarker: "Klik om een marker te plaatsen",
      },
      actions: {
        finish: "Bewaar",
        cancel: "Annuleer",
        removeLastVertex: "Verwijder laatste punt",
      },
      buttonTitles: {
        drawMarkerButton: "Plaats Marker",
        drawPolyButton: "Teken een vlak",
        drawLineButton: "Teken een lijn",
        drawCircleButton: "Teken een cirkel",
        drawRectButton: "Teken een vierkant",
        editButton: "Bewerk",
        dragButton: "Verplaats",
        cutButton: "Knip",
        deleteButton: "Verwijder",
        drawCircleMarkerButton: "Plaats Marker",
        snappingButton: "Snap gesleepte marker naar andere lagen en hoekpunten",
        pinningButton: "Speld gedeelde hoekpunten samen",
        rotateButton: "Laag roteren",
      },
      measurements: {
        totalLength: "Lengte",
        segmentLength: "Segmentlengte",
        area: "Gebied",
        radius: "Straal",
        perimeter: "Omtrek",
        height: "Hoogte",
        width: "Breedte",
        coordinates: "Positie",
        coordinatesMarker: "Positiemarker",
      },
    },
    Ys = {
      tooltips: {
        placeMarker: "Cliquez pour placer un marqueur",
        firstVertex: "Cliquez pour placer le premier sommet",
        continueLine: "Cliquez pour continuer à dessiner",
        finishLine: "Cliquez sur n'importe quel marqueur pour terminer",
        finishPoly: "Cliquez sur le premier marqueur pour terminer",
        finishRect: "Cliquez pour terminer",
        startCircle: "Cliquez pour placer le centre du cercle",
        finishCircle: "Cliquez pour finir le cercle",
        placeCircleMarker: "Cliquez pour placer le marqueur circulaire",
      },
      actions: {
        finish: "Terminer",
        cancel: "Annuler",
        removeLastVertex: "Retirer le dernier sommet",
      },
      buttonTitles: {
        drawMarkerButton: "Placer des marqueurs",
        drawPolyButton: "Dessiner des polygones",
        drawLineButton: "Dessiner des polylignes",
        drawCircleButton: "Dessiner un cercle",
        drawRectButton: "Dessiner un rectangle",
        editButton: "Éditer des calques",
        dragButton: "Déplacer des calques",
        cutButton: "Couper des calques",
        deleteButton: "Supprimer des calques",
        drawCircleMarkerButton: "Dessiner un marqueur circulaire",
        snappingButton: "Glisser le marqueur vers d'autres couches et sommets",
        pinningButton: "Épingler ensemble les sommets partagés",
        rotateButton: "Tourner des calques",
      },
      measurements: {
        totalLength: "Longueur",
        segmentLength: "Longueur de segment",
        area: "Surface",
        radius: "Rayon",
        perimeter: "Périmètre",
        height: "Hauteur",
        width: "Largeur",
        coordinates: "Position",
        coordinatesMarker: "Marqueur de position",
      },
    },
    Xs = {
      tooltips: {
        placeMarker: "单击放置标记",
        firstVertex: "单击放置首个顶点",
        continueLine: "单击继续绘制",
        finishLine: "单击任何存在的标记以完成",
        finishPoly: "单击第一个标记以完成",
        finishRect: "单击完成",
        startCircle: "单击放置圆心",
        finishCircle: "单击完成圆形",
        placeCircleMarker: "点击放置圆形标记",
      },
      actions: {
        finish: "完成",
        cancel: "取消",
        removeLastVertex: "移除最后的顶点",
      },
      buttonTitles: {
        drawMarkerButton: "绘制标记",
        drawPolyButton: "绘制多边形",
        drawLineButton: "绘制线段",
        drawCircleButton: "绘制圆形",
        drawRectButton: "绘制长方形",
        editButton: "编辑图层",
        dragButton: "拖拽图层",
        cutButton: "剪切图层",
        deleteButton: "删除图层",
        drawCircleMarkerButton: "画圆圈标记",
        snappingButton: "将拖动的标记捕捉到其他图层和顶点",
        pinningButton: "将共享顶点固定在一起",
        rotateButton: "旋转图层",
      },
      measurements: {
        totalLength: "长度",
        segmentLength: "段长度",
        area: "面积",
        radius: "半径",
        perimeter: "周长",
        height: "高度",
        width: "宽度",
        coordinates: "位置",
        coordinatesMarker: "位置标记",
      },
    },
    Ws = {
      tooltips: {
        placeMarker: "單擊放置標記",
        firstVertex: "單擊放置第一個頂點",
        continueLine: "單擊繼續繪製",
        finishLine: "單擊任何存在的標記以完成",
        finishPoly: "單擊第一個標記以完成",
        finishRect: "單擊完成",
        startCircle: "單擊放置圓心",
        finishCircle: "單擊完成圓形",
        placeCircleMarker: "點擊放置圓形標記",
      },
      actions: {
        finish: "完成",
        cancel: "取消",
        removeLastVertex: "移除最後一個頂點",
      },
      buttonTitles: {
        drawMarkerButton: "放置標記",
        drawPolyButton: "繪製多邊形",
        drawLineButton: "繪製線段",
        drawCircleButton: "繪製圓形",
        drawRectButton: "繪製方形",
        editButton: "編輯圖形",
        dragButton: "移動圖形",
        cutButton: "裁切圖形",
        deleteButton: "刪除圖形",
        drawCircleMarkerButton: "畫圓圈標記",
        snappingButton: "將拖動的標記對齊到其他圖層和頂點",
        pinningButton: "將共享頂點固定在一起",
        rotateButton: "旋轉圖形",
      },
      measurements: {
        totalLength: "长度",
        segmentLength: "段长度",
        area: "面积",
        radius: "半径",
        perimeter: "周长",
        height: "高度",
        width: "宽度",
        coordinates: "位置",
        coordinatesMarker: "位置标记",
      },
    },
    Qs = {
      tooltips: {
        placeMarker: "Clique para posicionar o marcador",
        firstVertex: "Clique para posicionar o primeiro vértice",
        continueLine: "Clique para continuar desenhando",
        finishLine: "Clique em qualquer marcador existente para finalizar",
        finishPoly: "Clique no primeiro marcador para finalizar",
        finishRect: "Clique para finalizar",
        startCircle: "Clique para posicionar o centro do círculo",
        finishCircle: "Clique para finalizar o círculo",
        placeCircleMarker: "Clique para posicionar o marcador circular",
        placeText: "Clique para inserir texto",
      },
      actions: {
        finish: "Finalizar",
        cancel: "Cancelar",
        removeLastVertex: "Remover último vértice",
      },
      buttonTitles: {
        drawMarkerButton: "Desenhar Marcador",
        drawPolyButton: "Desenhar Polígonos",
        drawLineButton: "Desenhar Linha Poligonal",
        drawCircleButton: "Desenhar Círculo",
        drawRectButton: "Desenhar Retângulo",
        editButton: "Editar Camadas",
        dragButton: "Arrastar Camadas",
        cutButton: "Recortar Camadas",
        deleteButton: "Remover Camadas",
        drawCircleMarkerButton: "Desenhar Marcador de Círculo",
        snappingButton:
          "Ajustar marcador arrastado a outras camadas e vértices",
        pinningButton: "Unir vértices compartilhados",
        rotateButton: "Rotacionar Camadas",
        drawTextButton: "Desenhar Texto",
        scaleButton: "Redimensionar Camadas",
        autoTracingButton: "Traçado Automático de Linha",
      },
      measurements: {
        totalLength: "Comprimento",
        segmentLength: "Comprimento do Segmento",
        area: "Área",
        radius: "Raio",
        perimeter: "Perímetro",
        height: "Altura",
        width: "Largura",
        coordinates: "Posição",
        coordinatesMarker: "Marcador de Posição",
      },
    },
    to = {
      tooltips: {
        placeMarker: "Clique para colocar marcador",
        firstVertex: "Clique para colocar primeiro vértice",
        continueLine: "Clique para continuar a desenhar",
        finishLine: "Clique num marcador existente para terminar",
        finishPoly: "Clique no primeiro marcador para terminar",
        finishRect: "Clique para terminar",
        startCircle: "Clique para colocar o centro do círculo",
        finishCircle: "Clique para terminar o círculo",
        placeCircleMarker: "Clique para colocar marcador de círculo",
        placeText: "Clique para colocar texto",
      },
      actions: {
        finish: "Terminar",
        cancel: "Cancelar",
        removeLastVertex: "Remover Último Vértice",
      },
      buttonTitles: {
        drawMarkerButton: "Desenhar Marcador",
        drawPolyButton: "Desenhar Polígonos",
        drawLineButton: "Desenhar Polilinha",
        drawCircleButton: "Desenhar Círculo",
        drawRectButton: "Desenhar Retângulo",
        editButton: "Editar Camadas",
        dragButton: "Arrastar Camadas",
        cutButton: "Cortar Camadas",
        deleteButton: "Remover Camadas",
        drawCircleMarkerButton: "Desenhar Marcador de Círculo",
        snappingButton:
          "Ajustar marcador arrastado a outras camadas e vértices",
        pinningButton: "Unir vértices partilhados",
        rotateButton: "Rodar Camadas",
        drawTextButton: "Desenhar Texto",
        scaleButton: "Escalar Camadas",
        autoTracingButton: "Traçado Automático de Linha",
      },
      measurements: {
        totalLength: "Comprimento",
        segmentLength: "Comprimento do Segmento",
        area: "Área",
        radius: "Raio",
        perimeter: "Perímetro",
        height: "Altura",
        width: "Largura",
        coordinates: "Posição",
        coordinatesMarker: "Marcador de Posição",
      },
    },
    eo = {
      tooltips: {
        placeMarker: "Kliknij, aby umieścić znacznik",
        firstVertex: "Kliknij, aby umieścić pierwszy wierzchołek",
        continueLine: "Kliknij, aby kontynuować rysowanie",
        finishLine: "Kliknij dowolny istniejący znacznik, aby zakończyć",
        finishPoly: "Kliknij pierwszy znacznik, aby zakończyć",
        finishRect: "Kliknij, aby zakończyć",
        startCircle: "Kliknij, aby umieścić środek okręgu",
        finishCircle: "Kliknij, aby zakończyć okrąg",
        placeCircleMarker: "Kliknij, aby umieścić znacznik okręgu",
        placeText: "Kliknij, aby umieścić tekst",
      },
      actions: {
        finish: "Zakończ",
        cancel: "Anuluj",
        removeLastVertex: "Usuń ostatni wierzchołek",
      },
      buttonTitles: {
        drawMarkerButton: "Rysuj znacznik",
        drawPolyButton: "Rysuj wielokąt",
        drawLineButton: "Rysuj linię",
        drawCircleButton: "Rysuj okrąg",
        drawRectButton: "Rysuj prostokąt",
        editButton: "Edytuj warstwy",
        dragButton: "Przeciągnij warstwy",
        cutButton: "Wytnij warstwy",
        deleteButton: "Usuń warstwy",
        drawCircleMarkerButton: "Rysuj znacznik okrągły",
        snappingButton:
          "Przyciągnij przenoszony znacznik do innych warstw i wierzchołków",
        pinningButton: "Przypnij wspólne wierzchołki razem",
        rotateButton: "Obróć warstwy",
        drawTextButton: "Rysuj tekst",
        scaleButton: "Skaluj warstwy",
        autoTracingButton: "Automatyczne śledzenie linii",
      },
      measurements: {
        totalLength: "Długość",
        segmentLength: "Długość odcinka",
        area: "Obszar",
        radius: "Promień",
        perimeter: "Obwód",
        height: "Wysokość",
        width: "Szerokość",
        coordinates: "Pozycja",
        coordinatesMarker: "Znacznik pozycji",
      },
    },
    io = {
      tooltips: {
        placeMarker: "Klicka för att placera markör",
        firstVertex: "Klicka för att placera första hörnet",
        continueLine: "Klicka för att fortsätta rita",
        finishLine: "Klicka på en existerande punkt för att slutföra",
        finishPoly: "Klicka på den första punkten för att slutföra",
        finishRect: "Klicka för att slutföra",
        startCircle: "Klicka för att placera cirkelns centrum",
        finishCircle: "Klicka för att slutföra cirkeln",
        placeCircleMarker: "Klicka för att placera cirkelmarkör",
      },
      actions: {
        finish: "Slutför",
        cancel: "Avbryt",
        removeLastVertex: "Ta bort sista hörnet",
      },
      buttonTitles: {
        drawMarkerButton: "Rita Markör",
        drawPolyButton: "Rita Polygoner",
        drawLineButton: "Rita Linje",
        drawCircleButton: "Rita Cirkel",
        drawRectButton: "Rita Rektangel",
        editButton: "Redigera Lager",
        dragButton: "Dra Lager",
        cutButton: "Klipp i Lager",
        deleteButton: "Ta bort Lager",
        drawCircleMarkerButton: "Rita Cirkelmarkör",
        snappingButton: "Snäpp dra markören till andra lager och hörn",
        pinningButton: "Fäst delade hörn tillsammans",
        rotateButton: "Rotera lagret",
      },
      measurements: {
        totalLength: "Längd",
        segmentLength: "Segmentlängd",
        area: "Område",
        radius: "Radie",
        perimeter: "Omkrets",
        height: "Höjd",
        width: "Bredd",
        coordinates: "Position",
        coordinatesMarker: "Positionsmarkör",
      },
    },
    ro = {
      tooltips: {
        placeMarker: "Κάντε κλικ για να τοποθετήσετε Δείκτη",
        firstVertex: "Κάντε κλικ για να τοποθετήσετε το πρώτο σημείο",
        continueLine: "Κάντε κλικ για να συνεχίσετε να σχεδιάζετε",
        finishLine:
          "Κάντε κλικ σε οποιονδήποτε υπάρχον σημείο για να ολοκληρωθεί",
        finishPoly: "Κάντε κλικ στο πρώτο σημείο για να τελειώσετε",
        finishRect: "Κάντε κλικ για να τελειώσετε",
        startCircle: "Κάντε κλικ για να τοποθετήσετε κέντρο Κύκλου",
        finishCircle: "Κάντε κλικ για να ολοκληρώσετε τον Κύκλο",
        placeCircleMarker: "Κάντε κλικ για να τοποθετήσετε Κυκλικό Δείκτη",
      },
      actions: {
        finish: "Τέλος",
        cancel: "Ακύρωση",
        removeLastVertex: "Κατάργηση τελευταίου σημείου",
      },
      buttonTitles: {
        drawMarkerButton: "Σχεδίαση Δείκτη",
        drawPolyButton: "Σχεδίαση Πολυγώνου",
        drawLineButton: "Σχεδίαση Γραμμής",
        drawCircleButton: "Σχεδίαση Κύκλου",
        drawRectButton: "Σχεδίαση Ορθογωνίου",
        editButton: "Επεξεργασία Επιπέδων",
        dragButton: "Μεταφορά Επιπέδων",
        cutButton: "Αποκοπή Επιπέδων",
        deleteButton: "Κατάργηση Επιπέδων",
        drawCircleMarkerButton: "Σχεδίαση Κυκλικού Δείκτη",
        snappingButton:
          "Προσκόλληση του Δείκτη μεταφοράς σε άλλα Επίπεδα και Κορυφές",
        pinningButton: "Περικοπή κοινών κορυφών μαζί",
        rotateButton: "Περιστρέψτε το στρώμα",
      },
    },
    no = {
      tooltips: {
        placeMarker: "Kattintson a jelölő elhelyezéséhez",
        firstVertex: "Kattintson az első pont elhelyezéséhez",
        continueLine: "Kattintson a következő pont elhelyezéséhez",
        finishLine: "A befejezéshez kattintson egy meglévő pontra",
        finishPoly: "A befejezéshez kattintson az első pontra",
        finishRect: "Kattintson a befejezéshez",
        startCircle: "Kattintson a kör középpontjának elhelyezéséhez",
        finishCircle: "Kattintson a kör befejezéséhez",
        placeCircleMarker: "Kattintson a körjelölő elhelyezéséhez",
      },
      actions: {
        finish: "Befejezés",
        cancel: "Mégse",
        removeLastVertex: "Utolsó pont eltávolítása",
      },
      buttonTitles: {
        drawMarkerButton: "Jelölő rajzolása",
        drawPolyButton: "Poligon rajzolása",
        drawLineButton: "Vonal rajzolása",
        drawCircleButton: "Kör rajzolása",
        drawRectButton: "Négyzet rajzolása",
        editButton: "Elemek szerkesztése",
        dragButton: "Elemek mozgatása",
        cutButton: "Elemek vágása",
        deleteButton: "Elemek törlése",
        drawCircleMarkerButton: "Kör jelölő rajzolása",
        snappingButton: "Kapcsolja a jelöltőt másik elemhez vagy ponthoz",
        pinningButton: "Közös pontok összekötése",
        rotateButton: "Fólia elforgatása",
      },
      measurements: {
        totalLength: "Hossz",
        segmentLength: "Szakasz hossza",
        area: "Terület",
        radius: "Sugár",
        perimeter: "Kerület",
        height: "Magasság",
        width: "Szélesség",
        coordinates: "Pozíció",
        coordinatesMarker: "Pozíció Jelölő",
      },
    },
    ao = {
      tooltips: {
        placeMarker: "Tryk for at placere en markør",
        firstVertex: "Tryk for at placere det første punkt",
        continueLine: "Tryk for at fortsætte linjen",
        finishLine: "Tryk på et eksisterende punkt for at afslutte",
        finishPoly: "Tryk på det første punkt for at afslutte",
        finishRect: "Tryk for at afslutte",
        startCircle: "Tryk for at placere cirklens center",
        finishCircle: "Tryk for at afslutte cirklen",
        placeCircleMarker: "Tryk for at placere en cirkelmarkør",
      },
      actions: {
        finish: "Afslut",
        cancel: "Afbryd",
        removeLastVertex: "Fjern sidste punkt",
      },
      buttonTitles: {
        drawMarkerButton: "Placer markør",
        drawPolyButton: "Tegn polygon",
        drawLineButton: "Tegn linje",
        drawCircleButton: "Tegn cirkel",
        drawRectButton: "Tegn firkant",
        editButton: "Rediger",
        dragButton: "Træk",
        cutButton: "Klip",
        deleteButton: "Fjern",
        drawCircleMarkerButton: "Tegn cirkelmarkør",
        snappingButton: "Fastgør trukket markør til andre elementer",
        pinningButton: "Sammenlæg delte elementer",
        rotateButton: "Roter laget",
      },
      measurements: {
        totalLength: "Længde",
        segmentLength: "Segmentlængde",
        area: "Område",
        radius: "Radius",
        perimeter: "Omkreds",
        height: "Højde",
        width: "Bredde",
        coordinates: "Position",
        coordinatesMarker: "Positionsmarkør",
      },
    },
    so = {
      tooltips: {
        placeMarker: "Klikk for å plassere punkt",
        firstVertex: "Klikk for å plassere første punkt",
        continueLine: "Klikk for å tegne videre",
        finishLine: "Klikk på et eksisterende punkt for å fullføre",
        finishPoly: "Klikk første punkt for å fullføre",
        finishRect: "Klikk for å fullføre",
        startCircle: "Klikk for å sette sirkel midtpunkt",
        finishCircle: "Klikk for å fullføre sirkel",
        placeCircleMarker: "Klikk for å plassere sirkel",
        placeText: "Klikk for å plassere tekst",
      },
      actions: {
        finish: "Fullfør",
        cancel: "Kanseller",
        removeLastVertex: "Fjern forrige punkt",
      },
      buttonTitles: {
        drawMarkerButton: "Tegn punkt",
        drawPolyButton: "Tegn flate",
        drawLineButton: "Tegn linje",
        drawCircleButton: "Tegn sirkel",
        drawRectButton: "Tegn rektangel",
        editButton: "Rediger objekter",
        dragButton: "Dra objekter",
        cutButton: "Kutt objekter",
        deleteButton: "Fjern objekter",
        drawCircleMarkerButton: "Tegn sirkel-punkt",
        snappingButton: "Fest dratt punkt til andre objekter og punkt",
        pinningButton: "Pin delte punkter sammen",
        rotateButton: "Rotér objekter",
        drawTextButton: "Tegn tekst",
        scaleButton: "Skalér objekter",
        autoTracingButton: "Automatisk sporing av linje",
      },
      measurements: {
        totalLength: "Lengde",
        segmentLength: "Segmentlengde",
        area: "Område",
        radius: "Radius",
        perimeter: "Omriss",
        height: "Høyde",
        width: "Bredde",
        coordinates: "Posisjon",
        coordinatesMarker: "Posisjonsmarkør",
      },
    },
    oo = {
      tooltips: {
        placeMarker: "کلیک برای جانمایی نشان",
        firstVertex: "کلیک برای رسم اولین رأس",
        continueLine: "کلیک برای ادامه رسم",
        finishLine: "کلیک روی هر نشان موجود برای پایان",
        finishPoly: "کلیک روی اولین نشان برای پایان",
        finishRect: "کلیک برای پایان",
        startCircle: "کلیک برای رسم مرکز دایره",
        finishCircle: "کلیک برای پایان رسم دایره",
        placeCircleMarker: "کلیک برای رسم نشان دایره",
        placeText: "کلیک برای نوشتن متن",
      },
      actions: {
        finish: "پایان",
        cancel: "لفو",
        removeLastVertex: "حذف آخرین رأس",
      },
      buttonTitles: {
        drawMarkerButton: "درج نشان",
        drawPolyButton: "رسم چندضلعی",
        drawLineButton: "رسم خط",
        drawCircleButton: "رسم دایره",
        drawRectButton: "رسم چهارضلعی",
        editButton: "ویرایش لایه‌ها",
        dragButton: "جابجایی لایه‌ها",
        cutButton: "برش لایه‌ها",
        deleteButton: "حذف لایه‌ها",
        drawCircleMarkerButton: "رسم نشان دایره",
        snappingButton: "نشانگر را به لایه‌ها و رئوس دیگر بکشید",
        pinningButton: "رئوس مشترک را با هم پین کنید",
        rotateButton: "چرخش لایه",
        drawTextButton: "رسم متن",
        scaleButton: "مقیاس‌گذاری",
        autoTracingButton: "ردیاب خودکار",
      },
      measurements: {
        totalLength: "طول",
        segmentLength: "طول بخش",
        area: "ناحیه",
        radius: "شعاع",
        perimeter: "محیط",
        height: "ارتفاع",
        width: "عرض",
        coordinates: "موقعیت",
        coordinatesMarker: "موقعیت نشان",
      },
    },
    lo = {
      tooltips: {
        placeMarker: "Натисніть, щоб нанести маркер",
        firstVertex: "Натисніть, щоб нанести першу вершину",
        continueLine: "Натисніть, щоб продовжити малювати",
        finishLine: "Натисніть будь-який існуючий маркер для завершення",
        finishPoly: "Виберіть перший маркер, щоб завершити",
        finishRect: "Натисніть, щоб завершити",
        startCircle: "Натисніть, щоб додати центр кола",
        finishCircle: "Натисніть, щоб завершити коло",
        placeCircleMarker: "Натисніть, щоб нанести круговий маркер",
      },
      actions: {
        finish: "Завершити",
        cancel: "Відмінити",
        removeLastVertex: "Видалити попередню вершину",
      },
      buttonTitles: {
        drawMarkerButton: "Малювати маркер",
        drawPolyButton: "Малювати полігон",
        drawLineButton: "Малювати криву",
        drawCircleButton: "Малювати коло",
        drawRectButton: "Малювати прямокутник",
        editButton: "Редагувати шари",
        dragButton: "Перенести шари",
        cutButton: "Вирізати шари",
        deleteButton: "Видалити шари",
        drawCircleMarkerButton: "Малювати круговий маркер",
        snappingButton:
          "Прив’язати перетягнутий маркер до інших шарів та вершин",
        pinningButton: "Зв'язати спільні вершини разом",
        rotateButton: "Повернути шар",
      },
    },
    uo = {
      tooltips: {
        placeMarker: "İşaretçi yerleştirmek için tıklayın",
        firstVertex: "İlk tepe noktasını yerleştirmek için tıklayın",
        continueLine: "Çizime devam etmek için tıklayın",
        finishLine: "Bitirmek için mevcut herhangi bir işaretçiyi tıklayın",
        finishPoly: "Bitirmek için ilk işaretçiyi tıklayın",
        finishRect: "Bitirmek için tıklayın",
        startCircle: "Daire merkezine yerleştirmek için tıklayın",
        finishCircle: "Daireyi bitirmek için tıklayın",
        placeCircleMarker: "Daire işaretçisi yerleştirmek için tıklayın",
      },
      actions: {
        finish: "Bitir",
        cancel: "İptal",
        removeLastVertex: "Son köşeyi kaldır",
      },
      buttonTitles: {
        drawMarkerButton: "Çizim İşaretçisi",
        drawPolyButton: "Çokgenler çiz",
        drawLineButton: "Çoklu çizgi çiz",
        drawCircleButton: "Çember çiz",
        drawRectButton: "Dikdörtgen çiz",
        editButton: "Katmanları düzenle",
        dragButton: "Katmanları sürükle",
        cutButton: "Katmanları kes",
        deleteButton: "Katmanları kaldır",
        drawCircleMarkerButton: "Daire işaretçisi çiz",
        snappingButton:
          "Sürüklenen işaretçiyi diğer katmanlara ve köşelere yapıştır",
        pinningButton: "Paylaşılan köşeleri birbirine sabitle",
        rotateButton: "Katmanı döndür",
      },
      measurements: {
        totalLength: "Uzunluk",
        segmentLength: "Segment uzunluğu",
        area: "Alan",
        radius: "Yarıçap",
        perimeter: "Çevre",
        height: "Yükseklik",
        width: "Genişlik",
        coordinates: "Konum",
        coordinatesMarker: "Konum İşaretçisi",
      },
    },
    ho = {
      tooltips: {
        placeMarker: "Kliknutím vytvoříte značku",
        firstVertex: "Kliknutím vytvoříte první objekt",
        continueLine: "Kliknutím pokračujte v kreslení",
        finishLine: "Kliknutí na libovolnou existující značku pro dokončení",
        finishPoly: "Vyberte první bod pro dokončení",
        finishRect: "Klikněte pro dokončení",
        startCircle: "Kliknutím přidejte střed kruhu",
        finishCircle: "Нажмите, чтобы задать радиус",
        placeCircleMarker: "Kliknutím nastavte poloměr",
      },
      actions: {
        finish: "Dokončit",
        cancel: "Zrušit",
        removeLastVertex: "Zrušit poslední akci",
      },
      buttonTitles: {
        drawMarkerButton: "Přidat značku",
        drawPolyButton: "Nakreslit polygon",
        drawLineButton: "Nakreslit křivku",
        drawCircleButton: "Nakreslit kruh",
        drawRectButton: "Nakreslit obdélník",
        editButton: "Upravit vrstvu",
        dragButton: "Přeneste vrstvu",
        cutButton: "Vyjmout vrstvu",
        deleteButton: "Smazat vrstvu",
        drawCircleMarkerButton: "Přidat kruhovou značku",
        snappingButton: "Navázat tažnou značku k dalším vrstvám a vrcholům",
        rotateButton: "Otočte vrstvu",
        pinningButton: "Spojit společné body dohromady",
      },
      measurements: {
        totalLength: "Délka",
        segmentLength: "Délka segmentu",
        area: "Plocha",
        radius: "Poloměr",
        perimeter: "Obvod",
        height: "Výška",
        width: "Šířka",
        coordinates: "Pozice",
        coordinatesMarker: "Značka pozice",
      },
    },
    po = {
      tooltips: {
        placeMarker: "クリックしてマーカーを配置",
        firstVertex: "クリックして最初の頂点を配置",
        continueLine: "クリックして描画を続ける",
        finishLine: "任意のマーカーをクリックして終了",
        finishPoly: "最初のマーカーをクリックして終了",
        finishRect: "クリックして終了",
        startCircle: "クリックして円の中心を配置",
        finishCircle: "クリックして円の描画を終了",
        placeCircleMarker: "クリックして円マーカーを配置",
        placeText: "クリックしてテキストを配置",
      },
      actions: {
        finish: "終了",
        cancel: "キャンセル",
        removeLastVertex: "最後の頂点を削除",
      },
      buttonTitles: {
        drawMarkerButton: "マーカーを描画",
        drawPolyButton: "ポリゴンを描画",
        drawLineButton: "折れ線を描画",
        drawCircleButton: "円を描画",
        drawRectButton: "矩形を描画",
        editButton: "レイヤーを編集",
        dragButton: "レイヤーをドラッグ",
        cutButton: "レイヤーを切り取り",
        deleteButton: "レイヤーを削除",
        drawCircleMarkerButton: "円マーカーを描画",
        snappingButton:
          "ドラッグしたマーカーを他のレイヤーや頂点にスナップする",
        pinningButton: "共有する頂点を同時に動かす",
        rotateButton: "レイヤーを回転",
        drawTextButton: "テキストを描画",
      },
      measurements: {
        totalLength: "全長",
        segmentLength: "セグメントの長さ",
        area: "エリア",
        radius: "半径",
        perimeter: "周囲",
        height: "高さ",
        width: "幅",
        coordinates: "座標",
        coordinatesMarker: "座標マーカー",
      },
    },
    co = {
      tooltips: {
        placeMarker: "Klikkaa asettaaksesi merkin",
        firstVertex: "Klikkaa asettaakseni ensimmäisen osuuden",
        continueLine: "Klikkaa jatkaaksesi piirtämistä",
        finishLine: "Klikkaa olemassa olevaa merkkiä lopettaaksesi",
        finishPoly: "Klikkaa ensimmäistä merkkiä lopettaaksesi",
        finishRect: "Klikkaa lopettaaksesi",
        startCircle: "Klikkaa asettaaksesi ympyrän keskipisteen",
        finishCircle: "Klikkaa lopettaaksesi ympyrän",
        placeCircleMarker: "Klikkaa asettaaksesi ympyrämerkin",
        placeText: "Klikkaa asettaaksesi tekstin",
      },
      actions: {
        finish: "Valmis",
        cancel: "Peruuta",
        removeLastVertex: "Poista viimeinen osuus",
      },
      buttonTitles: {
        drawMarkerButton: "Piirrä merkkejä",
        drawPolyButton: "Piirrä monikulmioita",
        drawLineButton: "Piirrä viivoja",
        drawCircleButton: "Piirrä ympyrä",
        drawRectButton: "Piirrä neliskulmioita",
        editButton: "Muokkaa",
        dragButton: "Siirrä",
        cutButton: "Leikkaa",
        deleteButton: "Poista",
        drawCircleMarkerButton: "Piirrä ympyrämerkki",
        snappingButton: "Kiinnitä siirrettävä merkki toisiin muotoihin",
        pinningButton: "Kiinnitä jaetut muodot yhteen",
        rotateButton: "Käännä",
        drawTextButton: "Piirrä tekstiä",
      },
      measurements: {
        totalLength: "Pituus",
        segmentLength: "Segmentin pituus",
        area: "Alue",
        radius: "Säde",
        perimeter: "Ympärysmitta",
        height: "Korkeus",
        width: "Leveys",
        coordinates: "Sijainti",
        coordinatesMarker: "Sijaintimerkki",
      },
    },
    go = {
      tooltips: {
        placeMarker: "마커 위치를 클릭하세요",
        firstVertex: "첫번째 꼭지점 위치을 클릭하세요",
        continueLine: "계속 그리려면 클릭하세요",
        finishLine: "끝내려면 기존 마커를 클릭하세요",
        finishPoly: "끝내려면 처음 마커를 클릭하세요",
        finishRect: "끝내려면 클릭하세요",
        startCircle: "원의 중심이 될 위치를 클릭하세요",
        finishCircle: "원을 끝내려면 클릭하세요",
        placeCircleMarker: "원 마커 위치를 클릭하세요",
        placeText: "텍스트 위치를 클릭하세요",
      },
      actions: {
        finish: "끝내기",
        cancel: "취소",
        removeLastVertex: "마지막 꼭지점 제거",
      },
      buttonTitles: {
        drawMarkerButton: "마커 그리기",
        drawPolyButton: "다각형 그리기",
        drawLineButton: "다각선 그리기",
        drawCircleButton: "원 그리기",
        drawRectButton: "직사각형 그리기",
        editButton: "레이어 편집하기",
        dragButton: "레이어 끌기",
        cutButton: "레이어 자르기",
        deleteButton: "레이어 제거하기",
        drawCircleMarkerButton: "원 마커 그리기",
        snappingButton: "잡아끈 마커를 다른 레이어 및 꼭지점에 들러붙게 하기",
        pinningButton: "공유 꼭지점을 함께 찍기",
        rotateButton: "레이어 회전하기",
        drawTextButton: "텍스트 그리기",
      },
      measurements: {
        totalLength: "길이",
        segmentLength: "세그먼트 길이",
        area: "면적",
        radius: "반지름",
        perimeter: "둘레",
        height: "높이",
        width: "너비",
        coordinates: "위치",
        coordinatesMarker: "위치 마커",
      },
    },
    _o = {
      tooltips: {
        placeMarker: "Маркерди жайгаштыруу үчүн басыңыз",
        firstVertex: "Биринчи чокуну жайгаштырууну үчүн басыңыз",
        continueLine: "Сүрөт тартууну улантуу үчүн басыңыз",
        finishLine: "Аяктоо үчүн учурдагы маркерди басыңыз",
        finishPoly: "Бүтүрүү үчүн биринчи маркерди басыңыз",
        finishRect: "Бүтүрүү үчүн басыңыз",
        startCircle: "Айлананын борборун жайгаштырууну үчүн басыңыз",
        finishCircle: "Айлананы бүтүрүү үчүн басыңыз",
        placeCircleMarker: "Тегерек маркерди жайгаштыруу үчүн басыңыз",
        placeText: "Текстти жайгаштыруу үчүн басыңыз",
      },
      actions: {
        finish: "Аягы",
        cancel: "Жок кылуу",
        removeLastVertex: "Акыркы чокуну өчүрүү",
      },
      buttonTitles: {
        drawMarkerButton: "Маркерди чизуу",
        drawPolyButton: "Полигон чизуу",
        drawLineButton: "Полилиния чизуу",
        drawCircleButton: "Дайынды чизуу",
        drawRectButton: "Прямоугольник чизуу",
        editButton: "Слоопту түзөтүү",
        dragButton: "Слоопту карап сүйлөү",
        cutButton: "Слооптун башын кесүү",
        deleteButton: "Слооптун өчүрүү",
        drawCircleMarkerButton: "Дайынды маркерди чизуу",
        snappingButton: "Башка слооптордун жана вертекстердин арасына чекилдөө",
        pinningButton: "Бөлүшкөн вертекстерди бирге тутуштуруу",
        rotateButton: "Слооптун өзгөртүү",
        drawTextButton: "Текст чизуу",
        scaleButton: "Слооптун өлчөмүн өзгөртүү",
        autoTracingButton: "Автоматтык тизмеги чизуу",
      },
      measurements: {
        totalLength: "Узундук",
        segmentLength: "Сегмент узундугу",
        area: "Аймак",
        radius: "Радиус",
        perimeter: "Периметр",
        height: "Диаметр",
        width: "Кенчилик",
        coordinates: "Координаттар",
        coordinatesMarker: "Маркердин координаттары",
      },
    },
    ce = {
      en: zs,
      de: Vs,
      it: Ks,
      id: qs,
      ro: Hs,
      ru: Js,
      es: $s,
      nl: Zs,
      fr: Ys,
      pt_br: Qs,
      pt_pt: to,
      zh: Xs,
      zh_tw: Ws,
      pl: eo,
      sv: io,
      el: ro,
      hu: no,
      da: ao,
      no: so,
      fa: oo,
      ua: lo,
      tr: uo,
      cz: ho,
      ja: po,
      fi: co,
      ko: go,
      ky: _o,
    },
    mo = {
      _globalEditModeEnabled: !1,
      enableGlobalEditMode(t) {
        let e = { snappable: this._globalSnappingEnabled, ...t };
        (this._globalEditModeEnabled = !0),
          this.Toolbar.toggleButton("editMode", this.globalEditModeEnabled()),
          L.PM.Utils.findLayers(this.map).forEach((i) => {
            this._isRelevantForEdit(i) && i.pm.enable(e);
          }),
          this.throttledReInitEdit ||
            (this.throttledReInitEdit = L.Util.throttle(
              this.handleLayerAdditionInGlobalEditMode,
              100,
              this
            )),
          (this._addedLayersEdit = {}),
          this.map.on("layeradd", this._layerAddedEdit, this),
          this.map.on("layeradd", this.throttledReInitEdit, this),
          this._fireGlobalEditModeToggled(!0);
      },
      disableGlobalEditMode() {
        (this._globalEditModeEnabled = !1),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            t.pm.disable();
          }),
          this.map.off("layeradd", this._layerAddedEdit, this),
          this.map.off("layeradd", this.throttledReInitEdit, this),
          this.Toolbar.toggleButton("editMode", this.globalEditModeEnabled()),
          this._fireGlobalEditModeToggled(!1);
      },
      globalEditEnabled() {
        return this.globalEditModeEnabled();
      },
      globalEditModeEnabled() {
        return this._globalEditModeEnabled;
      },
      toggleGlobalEditMode(t = this.globalOptions) {
        this.globalEditModeEnabled()
          ? this.disableGlobalEditMode()
          : this.enableGlobalEditMode(t);
      },
      handleLayerAdditionInGlobalEditMode() {
        let t = this._addedLayersEdit;
        if (((this._addedLayersEdit = {}), this.globalEditModeEnabled()))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForEdit(i) &&
              i.pm.enable({ ...this.globalOptions });
          }
      },
      _layerAddedEdit({ layer: t }) {
        this._addedLayersEdit[L.stamp(t)] = t;
      },
      _isRelevantForEdit(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowEditing
        );
      },
    },
    fo = mo,
    yo = {
      _globalDragModeEnabled: !1,
      enableGlobalDragMode() {
        let t = L.PM.Utils.findLayers(this.map);
        (this._globalDragModeEnabled = !0),
          (this._addedLayersDrag = {}),
          t.forEach((e) => {
            this._isRelevantForDrag(e) && e.pm.enableLayerDrag();
          }),
          this.throttledReInitDrag ||
            (this.throttledReInitDrag = L.Util.throttle(
              this.reinitGlobalDragMode,
              100,
              this
            )),
          this.map.on("layeradd", this._layerAddedDrag, this),
          this.map.on("layeradd", this.throttledReInitDrag, this),
          this.Toolbar.toggleButton("dragMode", this.globalDragModeEnabled()),
          this._fireGlobalDragModeToggled(!0);
      },
      disableGlobalDragMode() {
        let t = L.PM.Utils.findLayers(this.map);
        (this._globalDragModeEnabled = !1),
          t.forEach((e) => {
            e.pm.disableLayerDrag();
          }),
          this.map.off("layeradd", this._layerAddedDrag, this),
          this.map.off("layeradd", this.throttledReInitDrag, this),
          this.Toolbar.toggleButton("dragMode", this.globalDragModeEnabled()),
          this._fireGlobalDragModeToggled(!1);
      },
      globalDragModeEnabled() {
        return !!this._globalDragModeEnabled;
      },
      toggleGlobalDragMode() {
        this.globalDragModeEnabled()
          ? this.disableGlobalDragMode()
          : this.enableGlobalDragMode();
      },
      reinitGlobalDragMode() {
        let t = this._addedLayersDrag;
        if (((this._addedLayersDrag = {}), this.globalDragModeEnabled()))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForDrag(i) && i.pm.enableLayerDrag();
          }
      },
      _layerAddedDrag({ layer: t }) {
        this._addedLayersDrag[L.stamp(t)] = t;
      },
      _isRelevantForDrag(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.draggable
        );
      },
    },
    Lo = yo,
    bo = {
      _globalRemovalModeEnabled: !1,
      enableGlobalRemovalMode() {
        (this._globalRemovalModeEnabled = !0),
          this.map.eachLayer((t) => {
            this._isRelevantForRemoval(t) &&
              (t.pm.enabled() && t.pm.disable(),
              t.on("click", this.removeLayer, this));
          }),
          this.throttledReInitRemoval ||
            (this.throttledReInitRemoval = L.Util.throttle(
              this.handleLayerAdditionInGlobalRemovalMode,
              100,
              this
            )),
          (this._addedLayersRemoval = {}),
          this.map.on("layeradd", this._layerAddedRemoval, this),
          this.map.on("layeradd", this.throttledReInitRemoval, this),
          this.Toolbar.toggleButton(
            "removalMode",
            this.globalRemovalModeEnabled()
          ),
          this._fireGlobalRemovalModeToggled(!0);
      },
      disableGlobalRemovalMode() {
        (this._globalRemovalModeEnabled = !1),
          this.map.eachLayer((t) => {
            t.off("click", this.removeLayer, this);
          }),
          this.map.off("layeradd", this._layerAddedRemoval, this),
          this.map.off("layeradd", this.throttledReInitRemoval, this),
          this.Toolbar.toggleButton(
            "removalMode",
            this.globalRemovalModeEnabled()
          ),
          this._fireGlobalRemovalModeToggled(!1);
      },
      globalRemovalEnabled() {
        return this.globalRemovalModeEnabled();
      },
      globalRemovalModeEnabled() {
        return !!this._globalRemovalModeEnabled;
      },
      toggleGlobalRemovalMode() {
        this.globalRemovalModeEnabled()
          ? this.disableGlobalRemovalMode()
          : this.enableGlobalRemovalMode();
      },
      removeLayer(t) {
        let e = t.target;
        this._isRelevantForRemoval(e) &&
          !e.pm.dragging() &&
          (e.removeFrom(this.map.pm._getContainingLayer()),
          e.remove(),
          e instanceof L.LayerGroup
            ? (this._fireRemoveLayerGroup(e),
              this._fireRemoveLayerGroup(this.map, e))
            : (e.pm._fireRemove(e), e.pm._fireRemove(this.map, e)));
      },
      _isRelevantForRemoval(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowRemoval
        );
      },
      handleLayerAdditionInGlobalRemovalMode() {
        let t = this._addedLayersRemoval;
        if (((this._addedLayersRemoval = {}), this.globalRemovalModeEnabled()))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForRemoval(i) &&
              (i.pm.enabled() && i.pm.disable(),
              i.on("click", this.removeLayer, this));
          }
      },
      _layerAddedRemoval({ layer: t }) {
        this._addedLayersRemoval[L.stamp(t)] = t;
      },
    },
    Co = bo,
    Mo = {
      _globalRotateModeEnabled: !1,
      enableGlobalRotateMode() {
        (this._globalRotateModeEnabled = !0),
          L.PM.Utils.findLayers(this.map)
            .filter((t) => t instanceof L.Polyline)
            .forEach((t) => {
              this._isRelevantForRotate(t) && t.pm.enableRotate();
            }),
          this.throttledReInitRotate ||
            (this.throttledReInitRotate = L.Util.throttle(
              this.handleLayerAdditionInGlobalRotateMode,
              100,
              this
            )),
          (this._addedLayersRotate = {}),
          this.map.on("layeradd", this._layerAddedRotate, this),
          this.map.on("layeradd", this.throttledReInitRotate, this),
          this.Toolbar.toggleButton(
            "rotateMode",
            this.globalRotateModeEnabled()
          ),
          this._fireGlobalRotateModeToggled();
      },
      disableGlobalRotateMode() {
        (this._globalRotateModeEnabled = !1),
          L.PM.Utils.findLayers(this.map)
            .filter((t) => t instanceof L.Polyline)
            .forEach((t) => {
              t.pm.disableRotate();
            }),
          this.map.off("layeradd", this._layerAddedRotate, this),
          this.map.off("layeradd", this.throttledReInitRotate, this),
          this.Toolbar.toggleButton(
            "rotateMode",
            this.globalRotateModeEnabled()
          ),
          this._fireGlobalRotateModeToggled();
      },
      globalRotateModeEnabled() {
        return !!this._globalRotateModeEnabled;
      },
      toggleGlobalRotateMode() {
        this.globalRotateModeEnabled()
          ? this.disableGlobalRotateMode()
          : this.enableGlobalRotateMode();
      },
      _isRelevantForRotate(t) {
        return (
          t.pm &&
          t instanceof L.Polyline &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowRotation
        );
      },
      handleLayerAdditionInGlobalRotateMode() {
        let t = this._addedLayersRotate;
        if (((this._addedLayersRotate = {}), this.globalRotateModeEnabled()))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForRemoval(i) && i.pm.enableRotate();
          }
      },
      _layerAddedRotate({ layer: t }) {
        this._addedLayersRotate[L.stamp(t)] = t;
      },
    },
    vo = Mo,
    ko = {
      _globalScaleModeEnabled: !1,
      enableGlobalScaleMode() {
        (this._globalScaleModeEnabled = !0),
          L.PM.Utils.findLayers(this.map)
            .filter((t) => t instanceof L.Polyline)
            .forEach((t) => {
              this._isRelevantForScale(t) && t.pm.enableScale();
            }),
          this.throttledReInitScale ||
            (this.throttledReInitScale = L.Util.throttle(
              this._reinitGlobalScaleMode,
              100,
              this
            )),
          this.map.on("layeradd", this.throttledReInitScale, this),
          this.Toolbar.toggleButton("scaleMode", this.globalScaleModeEnabled()),
          this._fireGlobalScaleModeToggled();
      },
      disableGlobalScaleMode() {
        (this._globalScaleModeEnabled = !1),
          L.PM.Utils.findLayers(this.map)
            .filter((t) => t instanceof L.Polyline)
            .forEach((t) => {
              t.pm.disableScale();
            }),
          this.map.off("layeradd", this.throttledReInitScale, this),
          this.Toolbar.toggleButton("scaleMode", this.globalScaleModeEnabled()),
          this._fireGlobalScaleModeToggled();
      },
      globalScaleModeEnabled() {
        return !!this._globalScaleModeEnabled;
      },
      toggleGlobalScaleMode() {
        this.globalScaleModeEnabled()
          ? this.disableGlobalScaleMode()
          : this.enableGlobalScaleMode();
      },
      _reinitGlobalScaleMode({ layer: t }) {
        this._isRelevantForScale(t) &&
          this.globalScaleModeEnabled() &&
          (this.disableGlobalScaleMode(), this.enableGlobalScaleMode());
      },
      _isRelevantForScale(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowScale
        );
      },
    },
    Eo = ko,
    de = Q(vt()),
    st = 63710088e-1,
    Ir = {
      centimeters: st * 100,
      centimetres: st * 100,
      degrees: st / 111325,
      feet: st * 3.28084,
      inches: st * 39.37,
      kilometers: st / 1e3,
      kilometres: st / 1e3,
      meters: st,
      metres: st,
      miles: st / 1609.344,
      millimeters: st * 1e3,
      millimetres: st * 1e3,
      nauticalmiles: st / 1852,
      radians: 1,
      yards: st * 1.0936,
    };
  function Yt(t, e, i) {
    i === void 0 && (i = {});
    var r = { type: "Feature" };
    return (
      (i.id === 0 || i.id) && (r.id = i.id),
      i.bbox && (r.bbox = i.bbox),
      (r.properties = e || {}),
      (r.geometry = t),
      r
    );
  }
  function Xt(t, e, i) {
    if ((i === void 0 && (i = {}), !t))
      throw new Error("coordinates is required");
    if (!Array.isArray(t)) throw new Error("coordinates must be an Array");
    if (t.length < 2)
      throw new Error("coordinates must be at least 2 numbers long");
    if (!Gr(t[0]) || !Gr(t[1]))
      throw new Error("coordinates must contain numbers");
    var r = { type: "Point", coordinates: t };
    return Yt(r, e, i);
  }
  function ge(t, e, i) {
    if ((i === void 0 && (i = {}), t.length < 2))
      throw new Error("coordinates must be an array of two or more positions");
    var r = { type: "LineString", coordinates: t };
    return Yt(r, e, i);
  }
  function Ft(t, e) {
    e === void 0 && (e = {});
    var i = { type: "FeatureCollection" };
    return (
      e.id && (i.id = e.id), e.bbox && (i.bbox = e.bbox), (i.features = t), i
    );
  }
  function xo(t, e) {
    e === void 0 && (e = "kilometers");
    var i = Ir[e];
    if (!i) throw new Error(e + " units is invalid");
    return t * i;
  }
  function Bo(t, e) {
    e === void 0 && (e = "kilometers");
    var i = Ir[e];
    if (!i) throw new Error(e + " units is invalid");
    return t / i;
  }
  function Bi(t) {
    var e = t % (2 * Math.PI);
    return (e * 180) / Math.PI;
  }
  function ft(t) {
    var e = t % 360;
    return (e * Math.PI) / 180;
  }
  function Gr(t) {
    return !isNaN(t) && t !== null && !Array.isArray(t);
  }
  function wi(t, e, i) {
    if (t !== null)
      for (
        var r,
          n,
          a,
          s,
          o,
          l,
          u,
          p = 0,
          c = 0,
          b,
          x = t.type,
          w = x === "FeatureCollection",
          F = x === "Feature",
          O = w ? t.features.length : 1,
          I = 0;
        I < O;
        I++
      ) {
        (u = w ? t.features[I].geometry : F ? t.geometry : t),
          (b = u ? u.type === "GeometryCollection" : !1),
          (o = b ? u.geometries.length : 1);
        for (var f = 0; f < o; f++) {
          var C = 0,
            M = 0;
          if (((s = b ? u.geometries[f] : u), s !== null)) {
            l = s.coordinates;
            var T = s.type;
            switch (((p = 0), T)) {
              case null:
                break;
              case "Point":
                if (e(l, c, I, C, M) === !1) return !1;
                c++, C++;
                break;
              case "LineString":
              case "MultiPoint":
                for (r = 0; r < l.length; r++) {
                  if (e(l[r], c, I, C, M) === !1) return !1;
                  c++, T === "MultiPoint" && C++;
                }
                T === "LineString" && C++;
                break;
              case "Polygon":
              case "MultiLineString":
                for (r = 0; r < l.length; r++) {
                  for (n = 0; n < l[r].length - p; n++) {
                    if (e(l[r][n], c, I, C, M) === !1) return !1;
                    c++;
                  }
                  T === "MultiLineString" && C++, T === "Polygon" && M++;
                }
                T === "Polygon" && C++;
                break;
              case "MultiPolygon":
                for (r = 0; r < l.length; r++) {
                  for (M = 0, n = 0; n < l[r].length; n++) {
                    for (a = 0; a < l[r][n].length - p; a++) {
                      if (e(l[r][n][a], c, I, C, M) === !1) return !1;
                      c++;
                    }
                    M++;
                  }
                  C++;
                }
                break;
              case "GeometryCollection":
                for (r = 0; r < s.geometries.length; r++)
                  if (wi(s.geometries[r], e) === !1) return !1;
                break;
              default:
                throw new Error("Unknown Geometry Type");
            }
          }
        }
      }
  }
  function _e(t, e) {
    if (t.type === "Feature") e(t, 0);
    else if (t.type === "FeatureCollection")
      for (var i = 0; i < t.features.length && e(t.features[i], i) !== !1; i++);
  }
  function wo(t, e, i) {
    var r = i;
    return (
      _e(t, function (n, a) {
        a === 0 && i === void 0 ? (r = n) : (r = e(r, n, a));
      }),
      r
    );
  }
  function Nr(t, e) {
    var i,
      r,
      n,
      a,
      s,
      o,
      l,
      u,
      p,
      c,
      b = 0,
      x = t.type === "FeatureCollection",
      w = t.type === "Feature",
      F = x ? t.features.length : 1;
    for (i = 0; i < F; i++) {
      for (
        o = x ? t.features[i].geometry : w ? t.geometry : t,
          u = x ? t.features[i].properties : w ? t.properties : {},
          p = x ? t.features[i].bbox : w ? t.bbox : void 0,
          c = x ? t.features[i].id : w ? t.id : void 0,
          l = o ? o.type === "GeometryCollection" : !1,
          s = l ? o.geometries.length : 1,
          n = 0;
        n < s;
        n++
      ) {
        if (((a = l ? o.geometries[n] : o), a === null)) {
          if (e(null, b, u, p, c) === !1) return !1;
          continue;
        }
        switch (a.type) {
          case "Point":
          case "LineString":
          case "MultiPoint":
          case "Polygon":
          case "MultiLineString":
          case "MultiPolygon": {
            if (e(a, b, u, p, c) === !1) return !1;
            break;
          }
          case "GeometryCollection": {
            for (r = 0; r < a.geometries.length; r++)
              if (e(a.geometries[r], b, u, p, c) === !1) return !1;
            break;
          }
          default:
            throw new Error("Unknown Geometry Type");
        }
      }
      b++;
    }
  }
  function So(t, e, i) {
    var r = i;
    return (
      Nr(t, function (n, a, s, o, l) {
        a === 0 && i === void 0 ? (r = n) : (r = e(r, n, a, s, o, l));
      }),
      r
    );
  }
  function Si(t, e) {
    Nr(t, function (i, r, n, a, s) {
      var o = i === null ? null : i.type;
      switch (o) {
        case null:
        case "Point":
        case "LineString":
        case "Polygon":
          return e(Yt(i, n, { bbox: a, id: s }), r, 0) === !1 ? !1 : void 0;
      }
      var l;
      switch (o) {
        case "MultiPoint":
          l = "Point";
          break;
        case "MultiLineString":
          l = "LineString";
          break;
        case "MultiPolygon":
          l = "Polygon";
          break;
      }
      for (var u = 0; u < i.coordinates.length; u++) {
        var p = i.coordinates[u],
          c = { type: l, coordinates: p };
        if (e(Yt(c, n), r, u) === !1) return !1;
      }
    });
  }
  function Ti(t) {
    var e = [1 / 0, 1 / 0, -1 / 0, -1 / 0];
    return (
      wi(t, function (i) {
        e[0] > i[0] && (e[0] = i[0]),
          e[1] > i[1] && (e[1] = i[1]),
          e[2] < i[0] && (e[2] = i[0]),
          e[3] < i[1] && (e[3] = i[1]);
      }),
      e
    );
  }
  Ti.default = Ti;
  var me = Ti;
  function kt(t) {
    if (!t) throw new Error("coord is required");
    if (!Array.isArray(t)) {
      if (
        t.type === "Feature" &&
        t.geometry !== null &&
        t.geometry.type === "Point"
      )
        return t.geometry.coordinates;
      if (t.type === "Point") return t.coordinates;
    }
    if (
      Array.isArray(t) &&
      t.length >= 2 &&
      !Array.isArray(t[0]) &&
      !Array.isArray(t[1])
    )
      return t;
    throw new Error("coord must be GeoJSON Point or an Array of numbers");
  }
  function Et(t) {
    if (Array.isArray(t)) return t;
    if (t.type === "Feature") {
      if (t.geometry !== null) return t.geometry.coordinates;
    } else if (t.coordinates) return t.coordinates;
    throw new Error(
      "coords must be GeoJSON Feature, Geometry Object or an Array"
    );
  }
  function Ge(t) {
    return t.type === "Feature" ? t.geometry : t;
  }
  function jr(t, e) {
    return t.type === "FeatureCollection"
      ? "FeatureCollection"
      : t.type === "GeometryCollection"
      ? "GeometryCollection"
      : t.type === "Feature" && t.geometry !== null
      ? t.geometry.type
      : t.type;
  }
  function Ne(t, e, i) {
    if ((i === void 0 && (i = {}), !t)) throw new Error("point is required");
    if (!e) throw new Error("polygon is required");
    var r = kt(t),
      n = Ge(e),
      a = n.type,
      s = e.bbox,
      o = n.coordinates;
    if (s && To(r, s) === !1) return !1;
    a === "Polygon" && (o = [o]);
    for (var l = !1, u = 0; u < o.length && !l; u++)
      if (Ur(r, o[u][0], i.ignoreBoundary)) {
        for (var p = !1, c = 1; c < o[u].length && !p; )
          Ur(r, o[u][c], !i.ignoreBoundary) && (p = !0), c++;
        p || (l = !0);
      }
    return l;
  }
  function Ur(t, e, i) {
    var r = !1;
    e[0][0] === e[e.length - 1][0] &&
      e[0][1] === e[e.length - 1][1] &&
      (e = e.slice(0, e.length - 1));
    for (var n = 0, a = e.length - 1; n < e.length; a = n++) {
      var s = e[n][0],
        o = e[n][1],
        l = e[a][0],
        u = e[a][1],
        p =
          t[1] * (s - l) + o * (l - t[0]) + u * (t[0] - s) === 0 &&
          (s - t[0]) * (l - t[0]) <= 0 &&
          (o - t[1]) * (u - t[1]) <= 0;
      if (p) return !i;
      var c =
        o > t[1] != u > t[1] && t[0] < ((l - s) * (t[1] - o)) / (u - o) + s;
      c && (r = !r);
    }
    return r;
  }
  function To(t, e) {
    return e[0] <= t[0] && e[1] <= t[1] && e[2] >= t[0] && e[3] >= t[1];
  }
  function Po(t, e, i) {
    i === void 0 && (i = {});
    for (var r = kt(t), n = Et(e), a = 0; a < n.length - 1; a++) {
      var s = !1;
      if (
        (i.ignoreEndVertices &&
          (a === 0 && (s = "start"),
          a === n.length - 2 && (s = "end"),
          a === 0 && a + 1 === n.length - 1 && (s = "both")),
        Do(n[a], n[a + 1], r, s, typeof i.epsilon > "u" ? null : i.epsilon))
      )
        return !0;
    }
    return !1;
  }
  function Do(t, e, i, r, n) {
    var a = i[0],
      s = i[1],
      o = t[0],
      l = t[1],
      u = e[0],
      p = e[1],
      c = i[0] - o,
      b = i[1] - l,
      x = u - o,
      w = p - l,
      F = c * w - b * x;
    if (n !== null) {
      if (Math.abs(F) > n) return !1;
    } else if (F !== 0) return !1;
    if (r) {
      if (r === "start")
        return Math.abs(x) >= Math.abs(w)
          ? x > 0
            ? o < a && a <= u
            : u <= a && a < o
          : w > 0
          ? l < s && s <= p
          : p <= s && s < l;
      if (r === "end")
        return Math.abs(x) >= Math.abs(w)
          ? x > 0
            ? o <= a && a < u
            : u < a && a <= o
          : w > 0
          ? l <= s && s < p
          : p < s && s <= l;
      if (r === "both")
        return Math.abs(x) >= Math.abs(w)
          ? x > 0
            ? o < a && a < u
            : u < a && a < o
          : w > 0
          ? l < s && s < p
          : p < s && s < l;
    } else
      return Math.abs(x) >= Math.abs(w)
        ? x > 0
          ? o <= a && a <= u
          : u <= a && a <= o
        : w > 0
        ? l <= s && s <= p
        : p <= s && s <= l;
    return !1;
  }
  var fe = Po;
  function yt(t, e) {
    var i = Ge(t),
      r = Ge(e),
      n = i.type,
      a = r.type,
      s = i.coordinates,
      o = r.coordinates;
    switch (n) {
      case "Point":
        switch (a) {
          case "Point":
            return Pi(s, o);
          default:
            throw new Error("feature2 " + a + " geometry not supported");
        }
      case "MultiPoint":
        switch (a) {
          case "Point":
            return Ao(i, r);
          case "MultiPoint":
            return Fo(i, r);
          default:
            throw new Error("feature2 " + a + " geometry not supported");
        }
      case "LineString":
        switch (a) {
          case "Point":
            return fe(r, i, { ignoreEndVertices: !0 });
          case "LineString":
            return Io(i, r);
          case "MultiPoint":
            return Oo(i, r);
          default:
            throw new Error("feature2 " + a + " geometry not supported");
        }
      case "Polygon":
        switch (a) {
          case "Point":
            return Ne(r, i, { ignoreBoundary: !0 });
          case "LineString":
            return Go(i, r);
          case "Polygon":
            return No(i, r);
          case "MultiPoint":
            return Ro(i, r);
          default:
            throw new Error("feature2 " + a + " geometry not supported");
        }
      default:
        throw new Error("feature1 " + n + " geometry not supported");
    }
  }
  function Ao(t, e) {
    var i,
      r = !1;
    for (i = 0; i < t.coordinates.length; i++)
      if (Pi(t.coordinates[i], e.coordinates)) {
        r = !0;
        break;
      }
    return r;
  }
  function Fo(t, e) {
    for (var i = 0, r = e.coordinates; i < r.length; i++) {
      for (var n = r[i], a = !1, s = 0, o = t.coordinates; s < o.length; s++) {
        var l = o[s];
        if (Pi(n, l)) {
          a = !0;
          break;
        }
      }
      if (!a) return !1;
    }
    return !0;
  }
  function Oo(t, e) {
    for (var i = !1, r = 0, n = e.coordinates; r < n.length; r++) {
      var a = n[r];
      if ((fe(a, t, { ignoreEndVertices: !0 }) && (i = !0), !fe(a, t)))
        return !1;
    }
    return !!i;
  }
  function Ro(t, e) {
    for (var i = 0, r = e.coordinates; i < r.length; i++) {
      var n = r[i];
      if (!Ne(n, t, { ignoreBoundary: !0 })) return !1;
    }
    return !0;
  }
  function Io(t, e) {
    for (var i = !1, r = 0, n = e.coordinates; r < n.length; r++) {
      var a = n[r];
      if (
        (fe({ type: "Point", coordinates: a }, t, { ignoreEndVertices: !0 }) &&
          (i = !0),
        !fe({ type: "Point", coordinates: a }, t, { ignoreEndVertices: !1 }))
      )
        return !1;
    }
    return i;
  }
  function Go(t, e) {
    var i = !1,
      r = 0,
      n = me(t),
      a = me(e);
    if (!zr(n, a)) return !1;
    for (r; r < e.coordinates.length - 1; r++) {
      var s = jo(e.coordinates[r], e.coordinates[r + 1]);
      if (Ne({ type: "Point", coordinates: s }, t, { ignoreBoundary: !0 })) {
        i = !0;
        break;
      }
    }
    return i;
  }
  function No(t, e) {
    if (
      (t.type === "Feature" && t.geometry === null) ||
      (e.type === "Feature" && e.geometry === null)
    )
      return !1;
    var i = me(t),
      r = me(e);
    if (!zr(i, r)) return !1;
    for (var n = Ge(e).coordinates, a = 0, s = n; a < s.length; a++)
      for (var o = s[a], l = 0, u = o; l < u.length; l++) {
        var p = u[l];
        if (!Ne(p, t)) return !1;
      }
    return !0;
  }
  function zr(t, e) {
    return !(t[0] > e[0] || t[2] < e[2] || t[1] > e[1] || t[3] < e[3]);
  }
  function Pi(t, e) {
    return t[0] === e[0] && t[1] === e[1];
  }
  function jo(t, e) {
    return [(t[0] + e[0]) / 2, (t[1] + e[1]) / 2];
  }
  var Vr = (t) => () => t,
    Di = (t) => {
      let e = t ? (i, r) => r.minus(i).abs().isLessThanOrEqualTo(t) : Vr(!1);
      return (i, r) => (e(i, r) ? 0 : i.comparedTo(r));
    };
  function Uo(t) {
    let e = t
      ? (i, r, n, a, s) =>
          i
            .exponentiatedBy(2)
            .isLessThanOrEqualTo(
              a
                .minus(r)
                .exponentiatedBy(2)
                .plus(s.minus(n).exponentiatedBy(2))
                .times(t)
            )
      : Vr(!1);
    return (i, r, n) => {
      let a = i.x,
        s = i.y,
        o = n.x,
        l = n.y,
        u = s
          .minus(l)
          .times(r.x.minus(o))
          .minus(a.minus(o).times(r.y.minus(l)));
      return e(u, a, s, o, l) ? 0 : u.comparedTo(0);
    };
  }
  var zo = /^-?(?:\d+(?:\.\d*)?|\.\d+)(?:e[+-]?\d+)?$/i,
    Ai = Math.ceil,
    pt = Math.floor,
    ot = "[BigNumber Error] ",
    Kr = ot + "Number primitive has more than 15 significant digits: ",
    Lt = 1e14,
    V = 14,
    Fi = 9007199254740991,
    Oi = [
      1, 10, 100, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11, 1e12, 1e13,
    ],
    Ot = 1e7,
    tt = 1e9;
  function qr(t) {
    var e,
      i,
      r,
      n = (f.prototype = { constructor: f, toString: null, valueOf: null }),
      a = new f(1),
      s = 20,
      o = 4,
      l = -7,
      u = 21,
      p = -1e7,
      c = 1e7,
      b = !1,
      x = 1,
      w = 0,
      F = {
        prefix: "",
        groupSize: 3,
        secondaryGroupSize: 0,
        groupSeparator: ",",
        decimalSeparator: ".",
        fractionGroupSize: 0,
        fractionGroupSeparator: " ",
        suffix: "",
      },
      O = "0123456789abcdefghijklmnopqrstuvwxyz",
      I = !0;
    function f(h, d) {
      var m,
        g,
        _,
        y,
        v,
        E,
        B,
        P,
        D = this;
      if (!(D instanceof f)) return new f(h, d);
      if (d == null) {
        if (h && h._isBigNumber === !0) {
          (D.s = h.s),
            !h.c || h.e > c
              ? (D.c = D.e = null)
              : h.e < p
              ? (D.c = [(D.e = 0)])
              : ((D.e = h.e), (D.c = h.c.slice()));
          return;
        }
        if ((E = typeof h == "number") && h * 0 == 0) {
          if (((D.s = 1 / h < 0 ? ((h = -h), -1) : 1), h === ~~h)) {
            for (y = 0, v = h; v >= 10; v /= 10, y++);
            y > c ? (D.c = D.e = null) : ((D.e = y), (D.c = [h]));
            return;
          }
          P = String(h);
        } else {
          if (!zo.test((P = String(h)))) return r(D, P, E);
          D.s = P.charCodeAt(0) == 45 ? ((P = P.slice(1)), -1) : 1;
        }
        (y = P.indexOf(".")) > -1 && (P = P.replace(".", "")),
          (v = P.search(/e/i)) > 0
            ? (y < 0 && (y = v),
              (y += +P.slice(v + 1)),
              (P = P.substring(0, v)))
            : y < 0 && (y = P.length);
      } else {
        if ((W(d, 2, O.length, "Base"), d == 10 && I))
          return (D = new f(h)), k(D, s + D.e + 1, o);
        if (((P = String(h)), (E = typeof h == "number"))) {
          if (h * 0 != 0) return r(D, P, E, d);
          if (
            ((D.s = 1 / h < 0 ? ((P = P.slice(1)), -1) : 1),
            f.DEBUG && P.replace(/^0\.0*|\./, "").length > 15)
          )
            throw Error(Kr + h);
        } else D.s = P.charCodeAt(0) === 45 ? ((P = P.slice(1)), -1) : 1;
        for (m = O.slice(0, d), y = v = 0, B = P.length; v < B; v++)
          if (m.indexOf((g = P.charAt(v))) < 0) {
            if (g == ".") {
              if (v > y) {
                y = B;
                continue;
              }
            } else if (
              !_ &&
              ((P == P.toUpperCase() && (P = P.toLowerCase())) ||
                (P == P.toLowerCase() && (P = P.toUpperCase())))
            ) {
              (_ = !0), (v = -1), (y = 0);
              continue;
            }
            return r(D, String(h), E, d);
          }
        (E = !1),
          (P = i(P, d, 10, D.s)),
          (y = P.indexOf(".")) > -1 ? (P = P.replace(".", "")) : (y = P.length);
      }
      for (v = 0; P.charCodeAt(v) === 48; v++);
      for (B = P.length; P.charCodeAt(--B) === 48; );
      if ((P = P.slice(v, ++B))) {
        if (((B -= v), E && f.DEBUG && B > 15 && (h > Fi || h !== pt(h))))
          throw Error(Kr + D.s * h);
        if ((y = y - v - 1) > c) D.c = D.e = null;
        else if (y < p) D.c = [(D.e = 0)];
        else {
          if (
            ((D.e = y), (D.c = []), (v = (y + 1) % V), y < 0 && (v += V), v < B)
          ) {
            for (v && D.c.push(+P.slice(0, v)), B -= V; v < B; )
              D.c.push(+P.slice(v, (v += V)));
            v = V - (P = P.slice(v)).length;
          } else v -= B;
          for (; v--; P += "0");
          D.c.push(+P);
        }
      } else D.c = [(D.e = 0)];
    }
    (f.clone = qr),
      (f.ROUND_UP = 0),
      (f.ROUND_DOWN = 1),
      (f.ROUND_CEIL = 2),
      (f.ROUND_FLOOR = 3),
      (f.ROUND_HALF_UP = 4),
      (f.ROUND_HALF_DOWN = 5),
      (f.ROUND_HALF_EVEN = 6),
      (f.ROUND_HALF_CEIL = 7),
      (f.ROUND_HALF_FLOOR = 8),
      (f.EUCLID = 9),
      (f.config = f.set =
        function (h) {
          var d, m;
          if (h != null)
            if (typeof h == "object") {
              if (
                (h.hasOwnProperty((d = "DECIMAL_PLACES")) &&
                  ((m = h[d]), W(m, 0, tt, d), (s = m)),
                h.hasOwnProperty((d = "ROUNDING_MODE")) &&
                  ((m = h[d]), W(m, 0, 8, d), (o = m)),
                h.hasOwnProperty((d = "EXPONENTIAL_AT")) &&
                  ((m = h[d]),
                  m && m.pop
                    ? (W(m[0], -tt, 0, d),
                      W(m[1], 0, tt, d),
                      (l = m[0]),
                      (u = m[1]))
                    : (W(m, -tt, tt, d), (l = -(u = m < 0 ? -m : m)))),
                h.hasOwnProperty((d = "RANGE")))
              )
                if (((m = h[d]), m && m.pop))
                  W(m[0], -tt, -1, d),
                    W(m[1], 1, tt, d),
                    (p = m[0]),
                    (c = m[1]);
                else if ((W(m, -tt, tt, d), m)) p = -(c = m < 0 ? -m : m);
                else throw Error(ot + d + " cannot be zero: " + m);
              if (h.hasOwnProperty((d = "CRYPTO")))
                if (((m = h[d]), m === !!m))
                  if (m)
                    if (
                      typeof crypto < "u" &&
                      crypto &&
                      (crypto.getRandomValues || crypto.randomBytes)
                    )
                      b = m;
                    else throw ((b = !m), Error(ot + "crypto unavailable"));
                  else b = m;
                else throw Error(ot + d + " not true or false: " + m);
              if (
                (h.hasOwnProperty((d = "MODULO_MODE")) &&
                  ((m = h[d]), W(m, 0, 9, d), (x = m)),
                h.hasOwnProperty((d = "POW_PRECISION")) &&
                  ((m = h[d]), W(m, 0, tt, d), (w = m)),
                h.hasOwnProperty((d = "FORMAT")))
              )
                if (((m = h[d]), typeof m == "object")) F = m;
                else throw Error(ot + d + " not an object: " + m);
              if (h.hasOwnProperty((d = "ALPHABET")))
                if (
                  ((m = h[d]),
                  typeof m == "string" && !/^.?$|[+\-.\s]|(.).*\1/.test(m))
                )
                  (I = m.slice(0, 10) == "0123456789"), (O = m);
                else throw Error(ot + d + " invalid: " + m);
            } else throw Error(ot + "Object expected: " + h);
          return {
            DECIMAL_PLACES: s,
            ROUNDING_MODE: o,
            EXPONENTIAL_AT: [l, u],
            RANGE: [p, c],
            CRYPTO: b,
            MODULO_MODE: x,
            POW_PRECISION: w,
            FORMAT: F,
            ALPHABET: O,
          };
        }),
      (f.isBigNumber = function (h) {
        if (!h || h._isBigNumber !== !0) return !1;
        if (!f.DEBUG) return !0;
        var d,
          m,
          g = h.c,
          _ = h.e,
          y = h.s;
        t: if ({}.toString.call(g) == "[object Array]") {
          if ((y === 1 || y === -1) && _ >= -tt && _ <= tt && _ === pt(_)) {
            if (g[0] === 0) {
              if (_ === 0 && g.length === 1) return !0;
              break t;
            }
            if (
              ((d = (_ + 1) % V), d < 1 && (d += V), String(g[0]).length == d)
            ) {
              for (d = 0; d < g.length; d++)
                if (((m = g[d]), m < 0 || m >= Lt || m !== pt(m))) break t;
              if (m !== 0) return !0;
            }
          }
        } else if (
          g === null &&
          _ === null &&
          (y === null || y === 1 || y === -1)
        )
          return !0;
        throw Error(ot + "Invalid BigNumber: " + h);
      }),
      (f.maximum = f.max =
        function () {
          return M(arguments, -1);
        }),
      (f.minimum = f.min =
        function () {
          return M(arguments, 1);
        }),
      (f.random = (function () {
        var h = 9007199254740992,
          d =
            (Math.random() * h) & 2097151
              ? function () {
                  return pt(Math.random() * h);
                }
              : function () {
                  return (
                    ((Math.random() * 1073741824) | 0) * 8388608 +
                    ((Math.random() * 8388608) | 0)
                  );
                };
        return function (m) {
          var g,
            _,
            y,
            v,
            E,
            B = 0,
            P = [],
            D = new f(a);
          if ((m == null ? (m = s) : W(m, 0, tt), (v = Ai(m / V)), b))
            if (crypto.getRandomValues) {
              for (
                g = crypto.getRandomValues(new Uint32Array((v *= 2)));
                B < v;

              )
                (E = g[B] * 131072 + (g[B + 1] >>> 11)),
                  E >= 9e15
                    ? ((_ = crypto.getRandomValues(new Uint32Array(2))),
                      (g[B] = _[0]),
                      (g[B + 1] = _[1]))
                    : (P.push(E % 1e14), (B += 2));
              B = v / 2;
            } else if (crypto.randomBytes) {
              for (g = crypto.randomBytes((v *= 7)); B < v; )
                (E =
                  (g[B] & 31) * 281474976710656 +
                  g[B + 1] * 1099511627776 +
                  g[B + 2] * 4294967296 +
                  g[B + 3] * 16777216 +
                  (g[B + 4] << 16) +
                  (g[B + 5] << 8) +
                  g[B + 6]),
                  E >= 9e15
                    ? crypto.randomBytes(7).copy(g, B)
                    : (P.push(E % 1e14), (B += 7));
              B = v / 7;
            } else throw ((b = !1), Error(ot + "crypto unavailable"));
          if (!b) for (; B < v; ) (E = d()), E < 9e15 && (P[B++] = E % 1e14);
          for (
            v = P[--B],
              m %= V,
              v && m && ((E = Oi[V - m]), (P[B] = pt(v / E) * E));
            P[B] === 0;
            P.pop(), B--
          );
          if (B < 0) P = [(y = 0)];
          else {
            for (y = -1; P[0] === 0; P.splice(0, 1), y -= V);
            for (B = 1, E = P[0]; E >= 10; E /= 10, B++);
            B < V && (y -= V - B);
          }
          return (D.e = y), (D.c = P), D;
        };
      })()),
      (f.sum = function () {
        for (var h = 1, d = arguments, m = new f(d[0]); h < d.length; )
          m = m.plus(d[h++]);
        return m;
      }),
      (i = (function () {
        var h = "0123456789";
        function d(m, g, _, y) {
          for (var v, E = [0], B, P = 0, D = m.length; P < D; ) {
            for (B = E.length; B--; E[B] *= g);
            for (E[0] += y.indexOf(m.charAt(P++)), v = 0; v < E.length; v++)
              E[v] > _ - 1 &&
                (E[v + 1] == null && (E[v + 1] = 0),
                (E[v + 1] += (E[v] / _) | 0),
                (E[v] %= _));
          }
          return E.reverse();
        }
        return function (m, g, _, y, v) {
          var E,
            B,
            P,
            D,
            R,
            G,
            j,
            U,
            q = m.indexOf("."),
            H = s,
            K = o;
          for (
            q >= 0 &&
              ((D = w),
              (w = 0),
              (m = m.replace(".", "")),
              (U = new f(g)),
              (G = U.pow(m.length - q)),
              (w = D),
              (U.c = d(Tt(dt(G.c), G.e, "0"), 10, _, h)),
              (U.e = U.c.length)),
              j = d(m, g, _, v ? ((E = O), h) : ((E = h), O)),
              P = D = j.length;
            j[--D] == 0;
            j.pop()
          );
          if (!j[0]) return E.charAt(0);
          if (
            (q < 0
              ? --P
              : ((G.c = j),
                (G.e = P),
                (G.s = y),
                (G = e(G, U, H, K, _)),
                (j = G.c),
                (R = G.r),
                (P = G.e)),
            (B = P + H + 1),
            (q = j[B]),
            (D = _ / 2),
            (R = R || B < 0 || j[B + 1] != null),
            (R =
              K < 4
                ? (q != null || R) && (K == 0 || K == (G.s < 0 ? 3 : 2))
                : q > D ||
                  (q == D &&
                    (K == 4 ||
                      R ||
                      (K == 6 && j[B - 1] & 1) ||
                      K == (G.s < 0 ? 8 : 7)))),
            B < 1 || !j[0])
          )
            m = R ? Tt(E.charAt(1), -H, E.charAt(0)) : E.charAt(0);
          else {
            if (((j.length = B), R))
              for (--_; ++j[--B] > _; )
                (j[B] = 0), B || (++P, (j = [1].concat(j)));
            for (D = j.length; !j[--D]; );
            for (q = 0, m = ""; q <= D; m += E.charAt(j[q++]));
            m = Tt(m, P, E.charAt(0));
          }
          return m;
        };
      })()),
      (e = (function () {
        function h(g, _, y) {
          var v,
            E,
            B,
            P,
            D = 0,
            R = g.length,
            G = _ % Ot,
            j = (_ / Ot) | 0;
          for (g = g.slice(); R--; )
            (B = g[R] % Ot),
              (P = (g[R] / Ot) | 0),
              (v = j * B + P * G),
              (E = G * B + (v % Ot) * Ot + D),
              (D = ((E / y) | 0) + ((v / Ot) | 0) + j * P),
              (g[R] = E % y);
          return D && (g = [D].concat(g)), g;
        }
        function d(g, _, y, v) {
          var E, B;
          if (y != v) B = y > v ? 1 : -1;
          else
            for (E = B = 0; E < y; E++)
              if (g[E] != _[E]) {
                B = g[E] > _[E] ? 1 : -1;
                break;
              }
          return B;
        }
        function m(g, _, y, v) {
          for (var E = 0; y--; )
            (g[y] -= E),
              (E = g[y] < _[y] ? 1 : 0),
              (g[y] = E * v + g[y] - _[y]);
          for (; !g[0] && g.length > 1; g.splice(0, 1));
        }
        return function (g, _, y, v, E) {
          var B,
            P,
            D,
            R,
            G,
            j,
            U,
            q,
            H,
            K,
            J,
            it,
            ae,
            xe,
            Be,
            _t,
            Jt,
            lt = g.s == _.s ? 1 : -1,
            nt = g.c,
            X = _.c;
          if (!nt || !nt[0] || !X || !X[0])
            return new f(
              !g.s || !_.s || (nt ? X && nt[0] == X[0] : !X)
                ? NaN
                : (nt && nt[0] == 0) || !X
                ? lt * 0
                : lt / 0
            );
          for (
            q = new f(lt),
              H = q.c = [],
              P = g.e - _.e,
              lt = y + P + 1,
              E ||
                ((E = Lt),
                (P = ct(g.e / V) - ct(_.e / V)),
                (lt = (lt / V) | 0)),
              D = 0;
            X[D] == (nt[D] || 0);
            D++
          );
          if ((X[D] > (nt[D] || 0) && P--, lt < 0)) H.push(1), (R = !0);
          else {
            for (
              xe = nt.length,
                _t = X.length,
                D = 0,
                lt += 2,
                G = pt(E / (X[0] + 1)),
                G > 1 &&
                  ((X = h(X, G, E)),
                  (nt = h(nt, G, E)),
                  (_t = X.length),
                  (xe = nt.length)),
                ae = _t,
                K = nt.slice(0, _t),
                J = K.length;
              J < _t;
              K[J++] = 0
            );
            (Jt = X.slice()),
              (Jt = [0].concat(Jt)),
              (Be = X[0]),
              X[1] >= E / 2 && Be++;
            do {
              if (((G = 0), (B = d(X, K, _t, J)), B < 0)) {
                if (
                  ((it = K[0]),
                  _t != J && (it = it * E + (K[1] || 0)),
                  (G = pt(it / Be)),
                  G > 1)
                )
                  for (
                    G >= E && (G = E - 1),
                      j = h(X, G, E),
                      U = j.length,
                      J = K.length;
                    d(j, K, U, J) == 1;

                  )
                    G--, m(j, _t < U ? Jt : X, U, E), (U = j.length), (B = 1);
                else G == 0 && (B = G = 1), (j = X.slice()), (U = j.length);
                if (
                  (U < J && (j = [0].concat(j)),
                  m(K, j, J, E),
                  (J = K.length),
                  B == -1)
                )
                  for (; d(X, K, _t, J) < 1; )
                    G++, m(K, _t < J ? Jt : X, J, E), (J = K.length);
              } else B === 0 && (G++, (K = [0]));
              (H[D++] = G),
                K[0] ? (K[J++] = nt[ae] || 0) : ((K = [nt[ae]]), (J = 1));
            } while ((ae++ < xe || K[0] != null) && lt--);
            (R = K[0] != null), H[0] || H.splice(0, 1);
          }
          if (E == Lt) {
            for (D = 1, lt = H[0]; lt >= 10; lt /= 10, D++);
            k(q, y + (q.e = D + P * V - 1) + 1, v, R);
          } else (q.e = P), (q.r = +R);
          return q;
        };
      })());
    function C(h, d, m, g) {
      var _, y, v, E, B;
      if ((m == null ? (m = o) : W(m, 0, 8), !h.c)) return h.toString();
      if (((_ = h.c[0]), (v = h.e), d == null))
        (B = dt(h.c)),
          (B =
            g == 1 || (g == 2 && (v <= l || v >= u))
              ? Ue(B, v)
              : Tt(B, v, "0"));
      else if (
        ((h = k(new f(h), d, m)),
        (y = h.e),
        (B = dt(h.c)),
        (E = B.length),
        g == 1 || (g == 2 && (d <= y || y <= l)))
      ) {
        for (; E < d; B += "0", E++);
        B = Ue(B, y);
      } else if (((d -= v), (B = Tt(B, y, "0")), y + 1 > E)) {
        if (--d > 0) for (B += "."; d--; B += "0");
      } else if (((d += y - E), d > 0))
        for (y + 1 == E && (B += "."); d--; B += "0");
      return h.s < 0 && _ ? "-" + B : B;
    }
    function M(h, d) {
      for (var m, g, _ = 1, y = new f(h[0]); _ < h.length; _++)
        (g = new f(h[_])),
          (!g.s || (m = Kt(y, g)) === d || (m === 0 && y.s === d)) && (y = g);
      return y;
    }
    function T(h, d, m) {
      for (var g = 1, _ = d.length; !d[--_]; d.pop());
      for (_ = d[0]; _ >= 10; _ /= 10, g++);
      return (
        (m = g + m * V - 1) > c
          ? (h.c = h.e = null)
          : m < p
          ? (h.c = [(h.e = 0)])
          : ((h.e = m), (h.c = d)),
        h
      );
    }
    r = (function () {
      var h = /^(-?)0([xbo])(?=\w[\w.]*$)/i,
        d = /^([^.]+)\.$/,
        m = /^\.([^.]+)$/,
        g = /^-?(Infinity|NaN)$/,
        _ = /^\s*\+(?=[\w.])|^\s+|\s+$/g;
      return function (y, v, E, B) {
        var P,
          D = E ? v : v.replace(_, "");
        if (g.test(D)) y.s = isNaN(D) ? null : D < 0 ? -1 : 1;
        else {
          if (
            !E &&
            ((D = D.replace(h, function (R, G, j) {
              return (
                (P = (j = j.toLowerCase()) == "x" ? 16 : j == "b" ? 2 : 8),
                !B || B == P ? G : R
              );
            })),
            B && ((P = B), (D = D.replace(d, "$1").replace(m, "0.$1"))),
            v != D)
          )
            return new f(D, P);
          if (f.DEBUG)
            throw Error(
              ot + "Not a" + (B ? " base " + B : "") + " number: " + v
            );
          y.s = null;
        }
        y.c = y.e = null;
      };
    })();
    function k(h, d, m, g) {
      var _,
        y,
        v,
        E,
        B,
        P,
        D,
        R = h.c,
        G = Oi;
      if (R) {
        t: {
          for (_ = 1, E = R[0]; E >= 10; E /= 10, _++);
          if (((y = d - _), y < 0))
            (y += V),
              (v = d),
              (B = R[(P = 0)]),
              (D = pt((B / G[_ - v - 1]) % 10));
          else if (((P = Ai((y + 1) / V)), P >= R.length))
            if (g) {
              for (; R.length <= P; R.push(0));
              (B = D = 0), (_ = 1), (y %= V), (v = y - V + 1);
            } else break t;
          else {
            for (B = E = R[P], _ = 1; E >= 10; E /= 10, _++);
            (y %= V),
              (v = y - V + _),
              (D = v < 0 ? 0 : pt((B / G[_ - v - 1]) % 10));
          }
          if (
            ((g =
              g || d < 0 || R[P + 1] != null || (v < 0 ? B : B % G[_ - v - 1])),
            (g =
              m < 4
                ? (D || g) && (m == 0 || m == (h.s < 0 ? 3 : 2))
                : D > 5 ||
                  (D == 5 &&
                    (m == 4 ||
                      g ||
                      (m == 6 &&
                        (y > 0 ? (v > 0 ? B / G[_ - v] : 0) : R[P - 1]) % 10 &
                          1) ||
                      m == (h.s < 0 ? 8 : 7)))),
            d < 1 || !R[0])
          )
            return (
              (R.length = 0),
              g
                ? ((d -= h.e + 1),
                  (R[0] = G[(V - (d % V)) % V]),
                  (h.e = -d || 0))
                : (R[0] = h.e = 0),
              h
            );
          if (
            (y == 0
              ? ((R.length = P), (E = 1), P--)
              : ((R.length = P + 1),
                (E = G[V - y]),
                (R[P] = v > 0 ? pt((B / G[_ - v]) % G[v]) * E : 0)),
            g)
          )
            for (;;)
              if (P == 0) {
                for (y = 1, v = R[0]; v >= 10; v /= 10, y++);
                for (v = R[0] += E, E = 1; v >= 10; v /= 10, E++);
                y != E && (h.e++, R[0] == Lt && (R[0] = 1));
                break;
              } else {
                if (((R[P] += E), R[P] != Lt)) break;
                (R[P--] = 0), (E = 1);
              }
          for (y = R.length; R[--y] === 0; R.pop());
        }
        h.e > c ? (h.c = h.e = null) : h.e < p && (h.c = [(h.e = 0)]);
      }
      return h;
    }
    function S(h) {
      var d,
        m = h.e;
      return m === null
        ? h.toString()
        : ((d = dt(h.c)),
          (d = m <= l || m >= u ? Ue(d, m) : Tt(d, m, "0")),
          h.s < 0 ? "-" + d : d);
    }
    return (
      (n.absoluteValue = n.abs =
        function () {
          var h = new f(this);
          return h.s < 0 && (h.s = 1), h;
        }),
      (n.comparedTo = function (h, d) {
        return Kt(this, new f(h, d));
      }),
      (n.decimalPlaces = n.dp =
        function (h, d) {
          var m,
            g,
            _,
            y = this;
          if (h != null)
            return (
              W(h, 0, tt),
              d == null ? (d = o) : W(d, 0, 8),
              k(new f(y), h + y.e + 1, d)
            );
          if (!(m = y.c)) return null;
          if (((g = ((_ = m.length - 1) - ct(this.e / V)) * V), (_ = m[_])))
            for (; _ % 10 == 0; _ /= 10, g--);
          return g < 0 && (g = 0), g;
        }),
      (n.dividedBy = n.div =
        function (h, d) {
          return e(this, new f(h, d), s, o);
        }),
      (n.dividedToIntegerBy = n.idiv =
        function (h, d) {
          return e(this, new f(h, d), 0, 1);
        }),
      (n.exponentiatedBy = n.pow =
        function (h, d) {
          var m,
            g,
            _,
            y,
            v,
            E,
            B,
            P,
            D,
            R = this;
          if (((h = new f(h)), h.c && !h.isInteger()))
            throw Error(ot + "Exponent not an integer: " + S(h));
          if (
            (d != null && (d = new f(d)),
            (E = h.e > 14),
            !R.c ||
              !R.c[0] ||
              (R.c[0] == 1 && !R.e && R.c.length == 1) ||
              !h.c ||
              !h.c[0])
          )
            return (
              (D = new f(Math.pow(+S(R), E ? h.s * (2 - je(h)) : +S(h)))),
              d ? D.mod(d) : D
            );
          if (((B = h.s < 0), d)) {
            if (d.c ? !d.c[0] : !d.s) return new f(NaN);
            (g = !B && R.isInteger() && d.isInteger()), g && (R = R.mod(d));
          } else {
            if (
              h.e > 9 &&
              (R.e > 0 ||
                R.e < -1 ||
                (R.e == 0
                  ? R.c[0] > 1 || (E && R.c[1] >= 24e7)
                  : R.c[0] < 8e13 || (E && R.c[0] <= 9999975e7)))
            )
              return (
                (y = R.s < 0 && je(h) ? -0 : 0),
                R.e > -1 && (y = 1 / y),
                new f(B ? 1 / y : y)
              );
            w && (y = Ai(w / V + 2));
          }
          for (
            E
              ? ((m = new f(0.5)), B && (h.s = 1), (P = je(h)))
              : ((_ = Math.abs(+S(h))), (P = _ % 2)),
              D = new f(a);
            ;

          ) {
            if (P) {
              if (((D = D.times(R)), !D.c)) break;
              y ? D.c.length > y && (D.c.length = y) : g && (D = D.mod(d));
            }
            if (_) {
              if (((_ = pt(_ / 2)), _ === 0)) break;
              P = _ % 2;
            } else if (((h = h.times(m)), k(h, h.e + 1, 1), h.e > 14))
              P = je(h);
            else {
              if (((_ = +S(h)), _ === 0)) break;
              P = _ % 2;
            }
            (R = R.times(R)),
              y
                ? R.c && R.c.length > y && (R.c.length = y)
                : g && (R = R.mod(d));
          }
          return g
            ? D
            : (B && (D = a.div(D)), d ? D.mod(d) : y ? k(D, w, o, v) : D);
        }),
      (n.integerValue = function (h) {
        var d = new f(this);
        return h == null ? (h = o) : W(h, 0, 8), k(d, d.e + 1, h);
      }),
      (n.isEqualTo = n.eq =
        function (h, d) {
          return Kt(this, new f(h, d)) === 0;
        }),
      (n.isFinite = function () {
        return !!this.c;
      }),
      (n.isGreaterThan = n.gt =
        function (h, d) {
          return Kt(this, new f(h, d)) > 0;
        }),
      (n.isGreaterThanOrEqualTo = n.gte =
        function (h, d) {
          return (d = Kt(this, new f(h, d))) === 1 || d === 0;
        }),
      (n.isInteger = function () {
        return !!this.c && ct(this.e / V) > this.c.length - 2;
      }),
      (n.isLessThan = n.lt =
        function (h, d) {
          return Kt(this, new f(h, d)) < 0;
        }),
      (n.isLessThanOrEqualTo = n.lte =
        function (h, d) {
          return (d = Kt(this, new f(h, d))) === -1 || d === 0;
        }),
      (n.isNaN = function () {
        return !this.s;
      }),
      (n.isNegative = function () {
        return this.s < 0;
      }),
      (n.isPositive = function () {
        return this.s > 0;
      }),
      (n.isZero = function () {
        return !!this.c && this.c[0] == 0;
      }),
      (n.minus = function (h, d) {
        var m,
          g,
          _,
          y,
          v = this,
          E = v.s;
        if (((h = new f(h, d)), (d = h.s), !E || !d)) return new f(NaN);
        if (E != d) return (h.s = -d), v.plus(h);
        var B = v.e / V,
          P = h.e / V,
          D = v.c,
          R = h.c;
        if (!B || !P) {
          if (!D || !R) return D ? ((h.s = -d), h) : new f(R ? v : NaN);
          if (!D[0] || !R[0])
            return R[0] ? ((h.s = -d), h) : new f(D[0] ? v : o == 3 ? -0 : 0);
        }
        if (((B = ct(B)), (P = ct(P)), (D = D.slice()), (E = B - P))) {
          for (
            (y = E < 0) ? ((E = -E), (_ = D)) : ((P = B), (_ = R)),
              _.reverse(),
              d = E;
            d--;
            _.push(0)
          );
          _.reverse();
        } else
          for (
            g = (y = (E = D.length) < (d = R.length)) ? E : d, E = d = 0;
            d < g;
            d++
          )
            if (D[d] != R[d]) {
              y = D[d] < R[d];
              break;
            }
        if (
          (y && ((_ = D), (D = R), (R = _), (h.s = -h.s)),
          (d = (g = R.length) - (m = D.length)),
          d > 0)
        )
          for (; d--; D[m++] = 0);
        for (d = Lt - 1; g > E; ) {
          if (D[--g] < R[g]) {
            for (m = g; m && !D[--m]; D[m] = d);
            --D[m], (D[g] += Lt);
          }
          D[g] -= R[g];
        }
        for (; D[0] == 0; D.splice(0, 1), --P);
        return D[0]
          ? T(h, D, P)
          : ((h.s = o == 3 ? -1 : 1), (h.c = [(h.e = 0)]), h);
      }),
      (n.modulo = n.mod =
        function (h, d) {
          var m,
            g,
            _ = this;
          return (
            (h = new f(h, d)),
            !_.c || !h.s || (h.c && !h.c[0])
              ? new f(NaN)
              : !h.c || (_.c && !_.c[0])
              ? new f(_)
              : (x == 9
                  ? ((g = h.s),
                    (h.s = 1),
                    (m = e(_, h, 0, 3)),
                    (h.s = g),
                    (m.s *= g))
                  : (m = e(_, h, 0, x)),
                (h = _.minus(m.times(h))),
                !h.c[0] && x == 1 && (h.s = _.s),
                h)
          );
        }),
      (n.multipliedBy = n.times =
        function (h, d) {
          var m,
            g,
            _,
            y,
            v,
            E,
            B,
            P,
            D,
            R,
            G,
            j,
            U,
            q,
            H,
            K = this,
            J = K.c,
            it = (h = new f(h, d)).c;
          if (!J || !it || !J[0] || !it[0])
            return (
              !K.s || !h.s || (J && !J[0] && !it) || (it && !it[0] && !J)
                ? (h.c = h.e = h.s = null)
                : ((h.s *= K.s),
                  !J || !it ? (h.c = h.e = null) : ((h.c = [0]), (h.e = 0))),
              h
            );
          for (
            g = ct(K.e / V) + ct(h.e / V),
              h.s *= K.s,
              B = J.length,
              R = it.length,
              B < R && ((U = J), (J = it), (it = U), (_ = B), (B = R), (R = _)),
              _ = B + R,
              U = [];
            _--;
            U.push(0)
          );
          for (q = Lt, H = Ot, _ = R; --_ >= 0; ) {
            for (
              m = 0, G = it[_] % H, j = (it[_] / H) | 0, v = B, y = _ + v;
              y > _;

            )
              (P = J[--v] % H),
                (D = (J[v] / H) | 0),
                (E = j * P + D * G),
                (P = G * P + (E % H) * H + U[y] + m),
                (m = ((P / q) | 0) + ((E / H) | 0) + j * D),
                (U[y--] = P % q);
            U[y] = m;
          }
          return m ? ++g : U.splice(0, 1), T(h, U, g);
        }),
      (n.negated = function () {
        var h = new f(this);
        return (h.s = -h.s || null), h;
      }),
      (n.plus = function (h, d) {
        var m,
          g = this,
          _ = g.s;
        if (((h = new f(h, d)), (d = h.s), !_ || !d)) return new f(NaN);
        if (_ != d) return (h.s = -d), g.minus(h);
        var y = g.e / V,
          v = h.e / V,
          E = g.c,
          B = h.c;
        if (!y || !v) {
          if (!E || !B) return new f(_ / 0);
          if (!E[0] || !B[0]) return B[0] ? h : new f(E[0] ? g : _ * 0);
        }
        if (((y = ct(y)), (v = ct(v)), (E = E.slice()), (_ = y - v))) {
          for (
            _ > 0 ? ((v = y), (m = B)) : ((_ = -_), (m = E)), m.reverse();
            _--;
            m.push(0)
          );
          m.reverse();
        }
        for (
          _ = E.length,
            d = B.length,
            _ - d < 0 && ((m = B), (B = E), (E = m), (d = _)),
            _ = 0;
          d;

        )
          (_ = ((E[--d] = E[d] + B[d] + _) / Lt) | 0),
            (E[d] = Lt === E[d] ? 0 : E[d] % Lt);
        return _ && ((E = [_].concat(E)), ++v), T(h, E, v);
      }),
      (n.precision = n.sd =
        function (h, d) {
          var m,
            g,
            _,
            y = this;
          if (h != null && h !== !!h)
            return (
              W(h, 1, tt), d == null ? (d = o) : W(d, 0, 8), k(new f(y), h, d)
            );
          if (!(m = y.c)) return null;
          if (((_ = m.length - 1), (g = _ * V + 1), (_ = m[_]))) {
            for (; _ % 10 == 0; _ /= 10, g--);
            for (_ = m[0]; _ >= 10; _ /= 10, g++);
          }
          return h && y.e + 1 > g && (g = y.e + 1), g;
        }),
      (n.shiftedBy = function (h) {
        return W(h, -Fi, Fi), this.times("1e" + h);
      }),
      (n.squareRoot = n.sqrt =
        function () {
          var h,
            d,
            m,
            g,
            _,
            y = this,
            v = y.c,
            E = y.s,
            B = y.e,
            P = s + 4,
            D = new f("0.5");
          if (E !== 1 || !v || !v[0])
            return new f(!E || (E < 0 && (!v || v[0])) ? NaN : v ? y : 1 / 0);
          if (
            ((E = Math.sqrt(+S(y))),
            E == 0 || E == 1 / 0
              ? ((d = dt(v)),
                (d.length + B) % 2 == 0 && (d += "0"),
                (E = Math.sqrt(+d)),
                (B = ct((B + 1) / 2) - (B < 0 || B % 2)),
                E == 1 / 0
                  ? (d = "5e" + B)
                  : ((d = E.toExponential()),
                    (d = d.slice(0, d.indexOf("e") + 1) + B)),
                (m = new f(d)))
              : (m = new f(E + "")),
            m.c[0])
          ) {
            for (B = m.e, E = B + P, E < 3 && (E = 0); ; )
              if (
                ((_ = m),
                (m = D.times(_.plus(e(y, _, P, 1)))),
                dt(_.c).slice(0, E) === (d = dt(m.c)).slice(0, E))
              )
                if (
                  (m.e < B && --E,
                  (d = d.slice(E - 3, E + 1)),
                  d == "9999" || (!g && d == "4999"))
                ) {
                  if (!g && (k(_, _.e + s + 2, 0), _.times(_).eq(y))) {
                    m = _;
                    break;
                  }
                  (P += 4), (E += 4), (g = 1);
                } else {
                  (!+d || (!+d.slice(1) && d.charAt(0) == "5")) &&
                    (k(m, m.e + s + 2, 1), (h = !m.times(m).eq(y)));
                  break;
                }
          }
          return k(m, m.e + s + 1, o, h);
        }),
      (n.toExponential = function (h, d) {
        return h != null && (W(h, 0, tt), h++), C(this, h, d, 1);
      }),
      (n.toFixed = function (h, d) {
        return h != null && (W(h, 0, tt), (h = h + this.e + 1)), C(this, h, d);
      }),
      (n.toFormat = function (h, d, m) {
        var g,
          _ = this;
        if (m == null)
          h != null && d && typeof d == "object"
            ? ((m = d), (d = null))
            : h && typeof h == "object"
            ? ((m = h), (h = d = null))
            : (m = F);
        else if (typeof m != "object")
          throw Error(ot + "Argument not an object: " + m);
        if (((g = _.toFixed(h, d)), _.c)) {
          var y,
            v = g.split("."),
            E = +m.groupSize,
            B = +m.secondaryGroupSize,
            P = m.groupSeparator || "",
            D = v[0],
            R = v[1],
            G = _.s < 0,
            j = G ? D.slice(1) : D,
            U = j.length;
          if ((B && ((y = E), (E = B), (B = y), (U -= y)), E > 0 && U > 0)) {
            for (y = U % E || E, D = j.substr(0, y); y < U; y += E)
              D += P + j.substr(y, E);
            B > 0 && (D += P + j.slice(y)), G && (D = "-" + D);
          }
          g = R
            ? D +
              (m.decimalSeparator || "") +
              ((B = +m.fractionGroupSize)
                ? R.replace(
                    new RegExp("\\d{" + B + "}\\B", "g"),
                    "$&" + (m.fractionGroupSeparator || "")
                  )
                : R)
            : D;
        }
        return (m.prefix || "") + g + (m.suffix || "");
      }),
      (n.toFraction = function (h) {
        var d,
          m,
          g,
          _,
          y,
          v,
          E,
          B,
          P,
          D,
          R,
          G,
          j = this,
          U = j.c;
        if (
          h != null &&
          ((E = new f(h)), (!E.isInteger() && (E.c || E.s !== 1)) || E.lt(a))
        )
          throw Error(
            ot +
              "Argument " +
              (E.isInteger() ? "out of range: " : "not an integer: ") +
              S(E)
          );
        if (!U) return new f(j);
        for (
          d = new f(a),
            P = m = new f(a),
            g = B = new f(a),
            G = dt(U),
            y = d.e = G.length - j.e - 1,
            d.c[0] = Oi[(v = y % V) < 0 ? V + v : v],
            h = !h || E.comparedTo(d) > 0 ? (y > 0 ? d : P) : E,
            v = c,
            c = 1 / 0,
            E = new f(G),
            B.c[0] = 0;
          (D = e(E, d, 0, 1)), (_ = m.plus(D.times(g))), _.comparedTo(h) != 1;

        )
          (m = g),
            (g = _),
            (P = B.plus(D.times((_ = P)))),
            (B = _),
            (d = E.minus(D.times((_ = d)))),
            (E = _);
        return (
          (_ = e(h.minus(m), g, 0, 1)),
          (B = B.plus(_.times(P))),
          (m = m.plus(_.times(g))),
          (B.s = P.s = j.s),
          (y = y * 2),
          (R =
            e(P, g, y, o)
              .minus(j)
              .abs()
              .comparedTo(e(B, m, y, o).minus(j).abs()) < 1
              ? [P, g]
              : [B, m]),
          (c = v),
          R
        );
      }),
      (n.toNumber = function () {
        return +S(this);
      }),
      (n.toPrecision = function (h, d) {
        return h != null && W(h, 1, tt), C(this, h, d, 2);
      }),
      (n.toString = function (h) {
        var d,
          m = this,
          g = m.s,
          _ = m.e;
        return (
          _ === null
            ? g
              ? ((d = "Infinity"), g < 0 && (d = "-" + d))
              : (d = "NaN")
            : (h == null
                ? (d = _ <= l || _ >= u ? Ue(dt(m.c), _) : Tt(dt(m.c), _, "0"))
                : h === 10 && I
                ? ((m = k(new f(m), s + _ + 1, o)), (d = Tt(dt(m.c), m.e, "0")))
                : (W(h, 2, O.length, "Base"),
                  (d = i(Tt(dt(m.c), _, "0"), 10, h, g, !0))),
              g < 0 && m.c[0] && (d = "-" + d)),
          d
        );
      }),
      (n.valueOf = n.toJSON =
        function () {
          return S(this);
        }),
      (n._isBigNumber = !0),
      (n[Symbol.toStringTag] = "BigNumber"),
      (n[Symbol.for("nodejs.util.inspect.custom")] = n.valueOf),
      t != null && f.set(t),
      f
    );
  }
  function ct(t) {
    var e = t | 0;
    return t > 0 || t === e ? e : e - 1;
  }
  function dt(t) {
    for (var e, i, r = 1, n = t.length, a = t[0] + ""; r < n; ) {
      for (e = t[r++] + "", i = V - e.length; i--; e = "0" + e);
      a += e;
    }
    for (n = a.length; a.charCodeAt(--n) === 48; );
    return a.slice(0, n + 1 || 1);
  }
  function Kt(t, e) {
    var i,
      r,
      n = t.c,
      a = e.c,
      s = t.s,
      o = e.s,
      l = t.e,
      u = e.e;
    if (!s || !o) return null;
    if (((i = n && !n[0]), (r = a && !a[0]), i || r))
      return i ? (r ? 0 : -o) : s;
    if (s != o) return s;
    if (((i = s < 0), (r = l == u), !n || !a)) return r ? 0 : !n ^ i ? 1 : -1;
    if (!r) return (l > u) ^ i ? 1 : -1;
    for (o = (l = n.length) < (u = a.length) ? l : u, s = 0; s < o; s++)
      if (n[s] != a[s]) return (n[s] > a[s]) ^ i ? 1 : -1;
    return l == u ? 0 : (l > u) ^ i ? 1 : -1;
  }
  function W(t, e, i, r) {
    if (t < e || t > i || t !== pt(t))
      throw Error(
        ot +
          (r || "Argument") +
          (typeof t == "number"
            ? t < e || t > i
              ? " out of range: "
              : " not an integer: "
            : " not a primitive number: ") +
          String(t)
      );
  }
  function je(t) {
    var e = t.c.length - 1;
    return ct(t.e / V) == e && t.c[e] % 2 != 0;
  }
  function Ue(t, e) {
    return (
      (t.length > 1 ? t.charAt(0) + "." + t.slice(1) : t) +
      (e < 0 ? "e" : "e+") +
      e
    );
  }
  function Tt(t, e, i) {
    var r, n;
    if (e < 0) {
      for (n = i + "."; ++e; n += i);
      t = n + t;
    } else if (((r = t.length), ++e > r)) {
      for (n = i, e -= r; --e; n += i);
      t += n;
    } else e < r && (t = t.slice(0, e) + "." + t.slice(e));
    return t;
  }
  var Vo = qr(),
    xt = Vo,
    Ko = class {
      constructor(t) {
        z(this, "key");
        z(this, "left", null);
        z(this, "right", null);
        this.key = t;
      }
    },
    ye = class extends Ko {
      constructor(t) {
        super(t);
      }
    },
    qo = class {
      constructor() {
        z(this, "size", 0);
        z(this, "modificationCount", 0);
        z(this, "splayCount", 0);
      }
      splay(t) {
        let e = this.root;
        if (e == null) return this.compare(t, t), -1;
        let i = null,
          r = null,
          n = null,
          a = null,
          s = e,
          o = this.compare,
          l;
        for (;;)
          if (((l = o(s.key, t)), l > 0)) {
            let u = s.left;
            if (
              u == null ||
              ((l = o(u.key, t)),
              l > 0 &&
                ((s.left = u.right),
                (u.right = s),
                (s = u),
                (u = s.left),
                u == null))
            )
              break;
            i == null ? (r = s) : (i.left = s), (i = s), (s = u);
          } else if (l < 0) {
            let u = s.right;
            if (
              u == null ||
              ((l = o(u.key, t)),
              l < 0 &&
                ((s.right = u.left),
                (u.left = s),
                (s = u),
                (u = s.right),
                u == null))
            )
              break;
            n == null ? (a = s) : (n.right = s), (n = s), (s = u);
          } else break;
        return (
          n != null && ((n.right = s.left), (s.left = a)),
          i != null && ((i.left = s.right), (s.right = r)),
          this.root !== s && ((this.root = s), this.splayCount++),
          l
        );
      }
      splayMin(t) {
        let e = t,
          i = e.left;
        for (; i != null; ) {
          let r = i;
          (e.left = r.right), (r.right = e), (e = r), (i = e.left);
        }
        return e;
      }
      splayMax(t) {
        let e = t,
          i = e.right;
        for (; i != null; ) {
          let r = i;
          (e.right = r.left), (r.left = e), (e = r), (i = e.right);
        }
        return e;
      }
      _delete(t) {
        if (this.root == null || this.splay(t) != 0) return null;
        let e = this.root,
          i = e,
          r = e.left;
        if ((this.size--, r == null)) this.root = e.right;
        else {
          let n = e.right;
          (e = this.splayMax(r)), (e.right = n), (this.root = e);
        }
        return this.modificationCount++, i;
      }
      addNewRoot(t, e) {
        this.size++, this.modificationCount++;
        let i = this.root;
        if (i == null) {
          this.root = t;
          return;
        }
        e < 0
          ? ((t.left = i), (t.right = i.right), (i.right = null))
          : ((t.right = i), (t.left = i.left), (i.left = null)),
          (this.root = t);
      }
      _first() {
        let t = this.root;
        return t == null ? null : ((this.root = this.splayMin(t)), this.root);
      }
      _last() {
        let t = this.root;
        return t == null ? null : ((this.root = this.splayMax(t)), this.root);
      }
      clear() {
        (this.root = null), (this.size = 0), this.modificationCount++;
      }
      has(t) {
        return this.validKey(t) && this.splay(t) == 0;
      }
      defaultCompare() {
        return (t, e) => (t < e ? -1 : t > e ? 1 : 0);
      }
      wrap() {
        return {
          getRoot: () => this.root,
          setRoot: (t) => {
            this.root = t;
          },
          getSize: () => this.size,
          getModificationCount: () => this.modificationCount,
          getSplayCount: () => this.splayCount,
          setSplayCount: (t) => {
            this.splayCount = t;
          },
          splay: (t) => this.splay(t),
          has: (t) => this.has(t),
        };
      }
    },
    ze = class we extends qo {
      constructor(i, r) {
        super();
        z(this, "root", null);
        z(this, "compare");
        z(this, "validKey");
        z(this, Un, "[object Set]");
        (this.compare = i ?? this.defaultCompare()),
          (this.validKey = r ?? ((n) => n != null && n != null));
      }
      delete(i) {
        return this.validKey(i) ? this._delete(i) != null : !1;
      }
      deleteAll(i) {
        for (let r of i) this.delete(r);
      }
      forEach(i) {
        let r = this[Symbol.iterator](),
          n;
        for (; (n = r.next()), !n.done; ) i(n.value, n.value, this);
      }
      add(i) {
        let r = this.splay(i);
        return r != 0 && this.addNewRoot(new ye(i), r), this;
      }
      addAndReturn(i) {
        let r = this.splay(i);
        return r != 0 && this.addNewRoot(new ye(i), r), this.root.key;
      }
      addAll(i) {
        for (let r of i) this.add(r);
      }
      isEmpty() {
        return this.root == null;
      }
      isNotEmpty() {
        return this.root != null;
      }
      single() {
        if (this.size == 0) throw "Bad state: No element";
        if (this.size > 1) throw "Bad state: Too many element";
        return this.root.key;
      }
      first() {
        if (this.size == 0) throw "Bad state: No element";
        return this._first().key;
      }
      last() {
        if (this.size == 0) throw "Bad state: No element";
        return this._last().key;
      }
      lastBefore(i) {
        if (i == null) throw "Invalid arguments(s)";
        if (this.root == null) return null;
        if (this.splay(i) < 0) return this.root.key;
        let r = this.root.left;
        if (r == null) return null;
        let n = r.right;
        for (; n != null; ) (r = n), (n = r.right);
        return r.key;
      }
      firstAfter(i) {
        if (i == null) throw "Invalid arguments(s)";
        if (this.root == null) return null;
        if (this.splay(i) > 0) return this.root.key;
        let r = this.root.right;
        if (r == null) return null;
        let n = r.left;
        for (; n != null; ) (r = n), (n = r.left);
        return r.key;
      }
      retainAll(i) {
        let r = new we(this.compare, this.validKey),
          n = this.modificationCount;
        for (let a of i) {
          if (n != this.modificationCount)
            throw "Concurrent modification during iteration.";
          this.validKey(a) && this.splay(a) == 0 && r.add(this.root.key);
        }
        r.size != this.size &&
          ((this.root = r.root),
          (this.size = r.size),
          this.modificationCount++);
      }
      lookup(i) {
        return !this.validKey(i) || this.splay(i) != 0 ? null : this.root.key;
      }
      intersection(i) {
        let r = new we(this.compare, this.validKey);
        for (let n of this) i.has(n) && r.add(n);
        return r;
      }
      difference(i) {
        let r = new we(this.compare, this.validKey);
        for (let n of this) i.has(n) || r.add(n);
        return r;
      }
      union(i) {
        let r = this.clone();
        return r.addAll(i), r;
      }
      clone() {
        let i = new we(this.compare, this.validKey);
        return (i.size = this.size), (i.root = this.copyNode(this.root)), i;
      }
      copyNode(i) {
        if (i == null) return null;
        function r(a, s) {
          let o, l;
          do {
            if (((o = a.left), (l = a.right), o != null)) {
              let u = new ye(o.key);
              (s.left = u), r(o, u);
            }
            if (l != null) {
              let u = new ye(l.key);
              (s.right = u), (a = l), (s = u);
            }
          } while (l != null);
        }
        let n = new ye(i.key);
        return r(i, n), n;
      }
      toSet() {
        return this.clone();
      }
      entries() {
        return new Jo(this.wrap());
      }
      keys() {
        return this[Symbol.iterator]();
      }
      values() {
        return this[Symbol.iterator]();
      }
      [((zn = Symbol.iterator), (Un = Symbol.toStringTag), zn)]() {
        return new Ho(this.wrap());
      }
    },
    Hr = class {
      constructor(t) {
        z(this, "tree");
        z(this, "path", new Array());
        z(this, "modificationCount", null);
        z(this, "splayCount");
        (this.tree = t), (this.splayCount = t.getSplayCount());
      }
      [Symbol.iterator]() {
        return this;
      }
      next() {
        return this.moveNext()
          ? { done: !1, value: this.current() }
          : { done: !0, value: null };
      }
      current() {
        if (!this.path.length) return null;
        let t = this.path[this.path.length - 1];
        return this.getValue(t);
      }
      rebuildPath(t) {
        this.path.splice(0, this.path.length),
          this.tree.splay(t),
          this.path.push(this.tree.getRoot()),
          (this.splayCount = this.tree.getSplayCount());
      }
      findLeftMostDescendent(t) {
        for (; t != null; ) this.path.push(t), (t = t.left);
      }
      moveNext() {
        if (this.modificationCount != this.tree.getModificationCount()) {
          if (this.modificationCount == null) {
            this.modificationCount = this.tree.getModificationCount();
            let i = this.tree.getRoot();
            for (; i != null; ) this.path.push(i), (i = i.left);
            return this.path.length > 0;
          }
          throw "Concurrent modification during iteration.";
        }
        if (!this.path.length) return !1;
        this.splayCount != this.tree.getSplayCount() &&
          this.rebuildPath(this.path[this.path.length - 1].key);
        let t = this.path[this.path.length - 1],
          e = t.right;
        if (e != null) {
          for (; e != null; ) this.path.push(e), (e = e.left);
          return !0;
        }
        for (
          this.path.pop();
          this.path.length && this.path[this.path.length - 1].right === t;

        )
          t = this.path.pop();
        return this.path.length > 0;
      }
    },
    Ho = class extends Hr {
      getValue(t) {
        return t.key;
      }
    },
    Jo = class extends Hr {
      getValue(t) {
        return [t.key, t.key];
      }
    },
    $o = (t) => t,
    Zo = (t) => {
      if (t) {
        let e = new ze(Di(t)),
          i = new ze(Di(t)),
          r = (a, s) => s.addAndReturn(a),
          n = (a) => ({ x: r(a.x, e), y: r(a.y, i) });
        return n({ x: new xt(0), y: new xt(0) }), n;
      }
      return $o;
    },
    Ri = (t) => ({
      set: (e) => {
        Pt = Ri(e);
      },
      reset: () => Ri(t),
      compare: Di(t),
      snap: Zo(t),
      orient: Uo(t),
    }),
    Pt = Ri(),
    Le = (t, e) =>
      t.ll.x.isLessThanOrEqualTo(e.x) &&
      e.x.isLessThanOrEqualTo(t.ur.x) &&
      t.ll.y.isLessThanOrEqualTo(e.y) &&
      e.y.isLessThanOrEqualTo(t.ur.y),
    Ii = (t, e) => {
      if (
        e.ur.x.isLessThan(t.ll.x) ||
        t.ur.x.isLessThan(e.ll.x) ||
        e.ur.y.isLessThan(t.ll.y) ||
        t.ur.y.isLessThan(e.ll.y)
      )
        return null;
      let i = t.ll.x.isLessThan(e.ll.x) ? e.ll.x : t.ll.x,
        r = t.ur.x.isLessThan(e.ur.x) ? t.ur.x : e.ur.x,
        n = t.ll.y.isLessThan(e.ll.y) ? e.ll.y : t.ll.y,
        a = t.ur.y.isLessThan(e.ur.y) ? t.ur.y : e.ur.y;
      return { ll: { x: i, y: n }, ur: { x: r, y: a } };
    },
    Ve = (t, e) => t.x.times(e.y).minus(t.y.times(e.x)),
    Jr = (t, e) => t.x.times(e.x).plus(t.y.times(e.y)),
    Ke = (t) => Jr(t, t).sqrt(),
    Yo = (t, e, i) => {
      let r = { x: e.x.minus(t.x), y: e.y.minus(t.y) },
        n = { x: i.x.minus(t.x), y: i.y.minus(t.y) };
      return Ve(n, r).div(Ke(n)).div(Ke(r));
    },
    Xo = (t, e, i) => {
      let r = { x: e.x.minus(t.x), y: e.y.minus(t.y) },
        n = { x: i.x.minus(t.x), y: i.y.minus(t.y) };
      return Jr(n, r).div(Ke(n)).div(Ke(r));
    },
    $r = (t, e, i) =>
      e.y.isZero()
        ? null
        : { x: t.x.plus(e.x.div(e.y).times(i.minus(t.y))), y: i },
    Zr = (t, e, i) =>
      e.x.isZero()
        ? null
        : { x: i, y: t.y.plus(e.y.div(e.x).times(i.minus(t.x))) },
    Wo = (t, e, i, r) => {
      if (e.x.isZero()) return Zr(i, r, t.x);
      if (r.x.isZero()) return Zr(t, e, i.x);
      if (e.y.isZero()) return $r(i, r, t.y);
      if (r.y.isZero()) return $r(t, e, i.y);
      let n = Ve(e, r);
      if (n.isZero()) return null;
      let a = { x: i.x.minus(t.x), y: i.y.minus(t.y) },
        s = Ve(a, e).div(n),
        o = Ve(a, r).div(n),
        l = t.x.plus(o.times(e.x)),
        u = i.x.plus(s.times(r.x)),
        p = t.y.plus(o.times(e.y)),
        c = i.y.plus(s.times(r.y)),
        b = l.plus(u).div(2),
        x = p.plus(c).div(2);
      return { x: b, y: x };
    },
    Bt = class $n {
      constructor(e, i) {
        z(this, "point");
        z(this, "isLeft");
        z(this, "segment");
        z(this, "otherSE");
        z(this, "consumedBy");
        e.events === void 0 ? (e.events = [this]) : e.events.push(this),
          (this.point = e),
          (this.isLeft = i);
      }
      static compare(e, i) {
        let r = $n.comparePoints(e.point, i.point);
        return r !== 0
          ? r
          : (e.point !== i.point && e.link(i),
            e.isLeft !== i.isLeft
              ? e.isLeft
                ? 1
                : -1
              : qe.compare(e.segment, i.segment));
      }
      static comparePoints(e, i) {
        return e.x.isLessThan(i.x)
          ? -1
          : e.x.isGreaterThan(i.x)
          ? 1
          : e.y.isLessThan(i.y)
          ? -1
          : e.y.isGreaterThan(i.y)
          ? 1
          : 0;
      }
      link(e) {
        if (e.point === this.point)
          throw new Error("Tried to link already linked events");
        let i = e.point.events;
        for (let r = 0, n = i.length; r < n; r++) {
          let a = i[r];
          this.point.events.push(a), (a.point = this.point);
        }
        this.checkForConsuming();
      }
      checkForConsuming() {
        let e = this.point.events.length;
        for (let i = 0; i < e; i++) {
          let r = this.point.events[i];
          if (r.segment.consumedBy === void 0)
            for (let n = i + 1; n < e; n++) {
              let a = this.point.events[n];
              a.consumedBy === void 0 &&
                r.otherSE.point.events === a.otherSE.point.events &&
                r.segment.consume(a.segment);
            }
        }
      }
      getAvailableLinkedEvents() {
        let e = [];
        for (let i = 0, r = this.point.events.length; i < r; i++) {
          let n = this.point.events[i];
          n !== this &&
            !n.segment.ringOut &&
            n.segment.isInResult() &&
            e.push(n);
        }
        return e;
      }
      getLeftmostComparator(e) {
        let i = new Map(),
          r = (n) => {
            let a = n.otherSE;
            i.set(n, {
              sine: Yo(this.point, e.point, a.point),
              cosine: Xo(this.point, e.point, a.point),
            });
          };
        return (n, a) => {
          i.has(n) || r(n), i.has(a) || r(a);
          let { sine: s, cosine: o } = i.get(n),
            { sine: l, cosine: u } = i.get(a);
          return s.isGreaterThanOrEqualTo(0) && l.isGreaterThanOrEqualTo(0)
            ? o.isLessThan(u)
              ? 1
              : o.isGreaterThan(u)
              ? -1
              : 0
            : s.isLessThan(0) && l.isLessThan(0)
            ? o.isLessThan(u)
              ? -1
              : o.isGreaterThan(u)
              ? 1
              : 0
            : l.isLessThan(s)
            ? -1
            : l.isGreaterThan(s)
            ? 1
            : 0;
        };
      }
    },
    Qo = 0,
    qe = class hi {
      constructor(e, i, r, n) {
        z(this, "id");
        z(this, "leftSE");
        z(this, "rightSE");
        z(this, "rings");
        z(this, "windings");
        z(this, "ringOut");
        z(this, "consumedBy");
        z(this, "prev");
        z(this, "_prevInResult");
        z(this, "_beforeState");
        z(this, "_afterState");
        z(this, "_isInResult");
        (this.id = ++Qo),
          (this.leftSE = e),
          (e.segment = this),
          (e.otherSE = i),
          (this.rightSE = i),
          (i.segment = this),
          (i.otherSE = e),
          (this.rings = r),
          (this.windings = n);
      }
      static compare(e, i) {
        let r = e.leftSE.point.x,
          n = i.leftSE.point.x,
          a = e.rightSE.point.x,
          s = i.rightSE.point.x;
        if (s.isLessThan(r)) return 1;
        if (a.isLessThan(n)) return -1;
        let o = e.leftSE.point.y,
          l = i.leftSE.point.y,
          u = e.rightSE.point.y,
          p = i.rightSE.point.y;
        if (r.isLessThan(n)) {
          if (l.isLessThan(o) && l.isLessThan(u)) return 1;
          if (l.isGreaterThan(o) && l.isGreaterThan(u)) return -1;
          let c = e.comparePoint(i.leftSE.point);
          if (c < 0) return 1;
          if (c > 0) return -1;
          let b = i.comparePoint(e.rightSE.point);
          return b !== 0 ? b : -1;
        }
        if (r.isGreaterThan(n)) {
          if (o.isLessThan(l) && o.isLessThan(p)) return -1;
          if (o.isGreaterThan(l) && o.isGreaterThan(p)) return 1;
          let c = i.comparePoint(e.leftSE.point);
          if (c !== 0) return c;
          let b = e.comparePoint(i.rightSE.point);
          return b < 0 ? 1 : b > 0 ? -1 : 1;
        }
        if (o.isLessThan(l)) return -1;
        if (o.isGreaterThan(l)) return 1;
        if (a.isLessThan(s)) {
          let c = i.comparePoint(e.rightSE.point);
          if (c !== 0) return c;
        }
        if (a.isGreaterThan(s)) {
          let c = e.comparePoint(i.rightSE.point);
          if (c < 0) return 1;
          if (c > 0) return -1;
        }
        if (!a.eq(s)) {
          let c = u.minus(o),
            b = a.minus(r),
            x = p.minus(l),
            w = s.minus(n);
          if (c.isGreaterThan(b) && x.isLessThan(w)) return 1;
          if (c.isLessThan(b) && x.isGreaterThan(w)) return -1;
        }
        return a.isGreaterThan(s)
          ? 1
          : a.isLessThan(s) || u.isLessThan(p)
          ? -1
          : u.isGreaterThan(p)
          ? 1
          : e.id < i.id
          ? -1
          : e.id > i.id
          ? 1
          : 0;
      }
      static fromRing(e, i, r) {
        let n,
          a,
          s,
          o = Bt.comparePoints(e, i);
        if (o < 0) (n = e), (a = i), (s = 1);
        else if (o > 0) (n = i), (a = e), (s = -1);
        else
          throw new Error(
            `Tried to create degenerate segment at [${e.x}, ${e.y}]`
          );
        let l = new Bt(n, !0),
          u = new Bt(a, !1);
        return new hi(l, u, [r], [s]);
      }
      replaceRightSE(e) {
        (this.rightSE = e),
          (this.rightSE.segment = this),
          (this.rightSE.otherSE = this.leftSE),
          (this.leftSE.otherSE = this.rightSE);
      }
      bbox() {
        let e = this.leftSE.point.y,
          i = this.rightSE.point.y;
        return {
          ll: { x: this.leftSE.point.x, y: e.isLessThan(i) ? e : i },
          ur: { x: this.rightSE.point.x, y: e.isGreaterThan(i) ? e : i },
        };
      }
      vector() {
        return {
          x: this.rightSE.point.x.minus(this.leftSE.point.x),
          y: this.rightSE.point.y.minus(this.leftSE.point.y),
        };
      }
      isAnEndpoint(e) {
        return (
          (e.x.eq(this.leftSE.point.x) && e.y.eq(this.leftSE.point.y)) ||
          (e.x.eq(this.rightSE.point.x) && e.y.eq(this.rightSE.point.y))
        );
      }
      comparePoint(e) {
        return Pt.orient(this.leftSE.point, e, this.rightSE.point);
      }
      getIntersection(e) {
        let i = this.bbox(),
          r = e.bbox(),
          n = Ii(i, r);
        if (n === null) return null;
        let a = this.leftSE.point,
          s = this.rightSE.point,
          o = e.leftSE.point,
          l = e.rightSE.point,
          u = Le(i, o) && this.comparePoint(o) === 0,
          p = Le(r, a) && e.comparePoint(a) === 0,
          c = Le(i, l) && this.comparePoint(l) === 0,
          b = Le(r, s) && e.comparePoint(s) === 0;
        if (p && u) return b && !c ? s : !b && c ? l : null;
        if (p) return c && a.x.eq(l.x) && a.y.eq(l.y) ? null : a;
        if (u) return b && s.x.eq(o.x) && s.y.eq(o.y) ? null : o;
        if (b && c) return null;
        if (b) return s;
        if (c) return l;
        let x = Wo(a, this.vector(), o, e.vector());
        return x === null || !Le(n, x) ? null : Pt.snap(x);
      }
      split(e) {
        let i = [],
          r = e.events !== void 0,
          n = new Bt(e, !0),
          a = new Bt(e, !1),
          s = this.rightSE;
        this.replaceRightSE(a), i.push(a), i.push(n);
        let o = new hi(n, s, this.rings.slice(), this.windings.slice());
        return (
          Bt.comparePoints(o.leftSE.point, o.rightSE.point) > 0 &&
            o.swapEvents(),
          Bt.comparePoints(this.leftSE.point, this.rightSE.point) > 0 &&
            this.swapEvents(),
          r && (n.checkForConsuming(), a.checkForConsuming()),
          i
        );
      }
      swapEvents() {
        let e = this.rightSE;
        (this.rightSE = this.leftSE),
          (this.leftSE = e),
          (this.leftSE.isLeft = !0),
          (this.rightSE.isLeft = !1);
        for (let i = 0, r = this.windings.length; i < r; i++)
          this.windings[i] *= -1;
      }
      consume(e) {
        let i = this,
          r = e;
        for (; i.consumedBy; ) i = i.consumedBy;
        for (; r.consumedBy; ) r = r.consumedBy;
        let n = hi.compare(i, r);
        if (n !== 0) {
          if (n > 0) {
            let a = i;
            (i = r), (r = a);
          }
          if (i.prev === r) {
            let a = i;
            (i = r), (r = a);
          }
          for (let a = 0, s = r.rings.length; a < s; a++) {
            let o = r.rings[a],
              l = r.windings[a],
              u = i.rings.indexOf(o);
            u === -1
              ? (i.rings.push(o), i.windings.push(l))
              : (i.windings[u] += l);
          }
          (r.rings = null),
            (r.windings = null),
            (r.consumedBy = i),
            (r.leftSE.consumedBy = i.leftSE),
            (r.rightSE.consumedBy = i.rightSE);
        }
      }
      prevInResult() {
        return this._prevInResult !== void 0
          ? this._prevInResult
          : (this.prev
              ? this.prev.isInResult()
                ? (this._prevInResult = this.prev)
                : (this._prevInResult = this.prev.prevInResult())
              : (this._prevInResult = null),
            this._prevInResult);
      }
      beforeState() {
        if (this._beforeState !== void 0) return this._beforeState;
        if (!this.prev)
          this._beforeState = { rings: [], windings: [], multiPolys: [] };
        else {
          let e = this.prev.consumedBy || this.prev;
          this._beforeState = e.afterState();
        }
        return this._beforeState;
      }
      afterState() {
        if (this._afterState !== void 0) return this._afterState;
        let e = this.beforeState();
        this._afterState = {
          rings: e.rings.slice(0),
          windings: e.windings.slice(0),
          multiPolys: [],
        };
        let i = this._afterState.rings,
          r = this._afterState.windings,
          n = this._afterState.multiPolys;
        for (let o = 0, l = this.rings.length; o < l; o++) {
          let u = this.rings[o],
            p = this.windings[o],
            c = i.indexOf(u);
          c === -1 ? (i.push(u), r.push(p)) : (r[c] += p);
        }
        let a = [],
          s = [];
        for (let o = 0, l = i.length; o < l; o++) {
          if (r[o] === 0) continue;
          let u = i[o],
            p = u.poly;
          if (s.indexOf(p) === -1)
            if (u.isExterior) a.push(p);
            else {
              s.indexOf(p) === -1 && s.push(p);
              let c = a.indexOf(u.poly);
              c !== -1 && a.splice(c, 1);
            }
        }
        for (let o = 0, l = a.length; o < l; o++) {
          let u = a[o].multiPoly;
          n.indexOf(u) === -1 && n.push(u);
        }
        return this._afterState;
      }
      isInResult() {
        if (this.consumedBy) return !1;
        if (this._isInResult !== void 0) return this._isInResult;
        let e = this.beforeState().multiPolys,
          i = this.afterState().multiPolys;
        switch (Ce.type) {
          case "union": {
            let r = e.length === 0,
              n = i.length === 0;
            this._isInResult = r !== n;
            break;
          }
          case "intersection": {
            let r, n;
            e.length < i.length
              ? ((r = e.length), (n = i.length))
              : ((r = i.length), (n = e.length)),
              (this._isInResult = n === Ce.numMultiPolys && r < n);
            break;
          }
          case "xor": {
            let r = Math.abs(e.length - i.length);
            this._isInResult = r % 2 === 1;
            break;
          }
          case "difference": {
            let r = (n) => n.length === 1 && n[0].isSubject;
            this._isInResult = r(e) !== r(i);
            break;
          }
        }
        return this._isInResult;
      }
    },
    Yr = class {
      constructor(t, e, i) {
        z(this, "poly");
        z(this, "isExterior");
        z(this, "segments");
        z(this, "bbox");
        if (!Array.isArray(t) || t.length === 0)
          throw new Error(
            "Input geometry is not a valid Polygon or MultiPolygon"
          );
        if (
          ((this.poly = e),
          (this.isExterior = i),
          (this.segments = []),
          typeof t[0][0] != "number" || typeof t[0][1] != "number")
        )
          throw new Error(
            "Input geometry is not a valid Polygon or MultiPolygon"
          );
        let r = Pt.snap({ x: new xt(t[0][0]), y: new xt(t[0][1]) });
        this.bbox = { ll: { x: r.x, y: r.y }, ur: { x: r.x, y: r.y } };
        let n = r;
        for (let a = 1, s = t.length; a < s; a++) {
          if (typeof t[a][0] != "number" || typeof t[a][1] != "number")
            throw new Error(
              "Input geometry is not a valid Polygon or MultiPolygon"
            );
          let o = Pt.snap({ x: new xt(t[a][0]), y: new xt(t[a][1]) });
          (o.x.eq(n.x) && o.y.eq(n.y)) ||
            (this.segments.push(qe.fromRing(n, o, this)),
            o.x.isLessThan(this.bbox.ll.x) && (this.bbox.ll.x = o.x),
            o.y.isLessThan(this.bbox.ll.y) && (this.bbox.ll.y = o.y),
            o.x.isGreaterThan(this.bbox.ur.x) && (this.bbox.ur.x = o.x),
            o.y.isGreaterThan(this.bbox.ur.y) && (this.bbox.ur.y = o.y),
            (n = o));
        }
        (!r.x.eq(n.x) || !r.y.eq(n.y)) &&
          this.segments.push(qe.fromRing(n, r, this));
      }
      getSweepEvents() {
        let t = [];
        for (let e = 0, i = this.segments.length; e < i; e++) {
          let r = this.segments[e];
          t.push(r.leftSE), t.push(r.rightSE);
        }
        return t;
      }
    },
    tl = class {
      constructor(t, e) {
        z(this, "multiPoly");
        z(this, "exteriorRing");
        z(this, "interiorRings");
        z(this, "bbox");
        if (!Array.isArray(t))
          throw new Error(
            "Input geometry is not a valid Polygon or MultiPolygon"
          );
        (this.exteriorRing = new Yr(t[0], this, !0)),
          (this.bbox = {
            ll: {
              x: this.exteriorRing.bbox.ll.x,
              y: this.exteriorRing.bbox.ll.y,
            },
            ur: {
              x: this.exteriorRing.bbox.ur.x,
              y: this.exteriorRing.bbox.ur.y,
            },
          }),
          (this.interiorRings = []);
        for (let i = 1, r = t.length; i < r; i++) {
          let n = new Yr(t[i], this, !1);
          n.bbox.ll.x.isLessThan(this.bbox.ll.x) &&
            (this.bbox.ll.x = n.bbox.ll.x),
            n.bbox.ll.y.isLessThan(this.bbox.ll.y) &&
              (this.bbox.ll.y = n.bbox.ll.y),
            n.bbox.ur.x.isGreaterThan(this.bbox.ur.x) &&
              (this.bbox.ur.x = n.bbox.ur.x),
            n.bbox.ur.y.isGreaterThan(this.bbox.ur.y) &&
              (this.bbox.ur.y = n.bbox.ur.y),
            this.interiorRings.push(n);
        }
        this.multiPoly = e;
      }
      getSweepEvents() {
        let t = this.exteriorRing.getSweepEvents();
        for (let e = 0, i = this.interiorRings.length; e < i; e++) {
          let r = this.interiorRings[e].getSweepEvents();
          for (let n = 0, a = r.length; n < a; n++) t.push(r[n]);
        }
        return t;
      }
    },
    Xr = class {
      constructor(t, e) {
        z(this, "isSubject");
        z(this, "polys");
        z(this, "bbox");
        if (!Array.isArray(t))
          throw new Error(
            "Input geometry is not a valid Polygon or MultiPolygon"
          );
        try {
          typeof t[0][0][0] == "number" && (t = [t]);
        } catch {}
        (this.polys = []),
          (this.bbox = {
            ll: {
              x: new xt(Number.POSITIVE_INFINITY),
              y: new xt(Number.POSITIVE_INFINITY),
            },
            ur: {
              x: new xt(Number.NEGATIVE_INFINITY),
              y: new xt(Number.NEGATIVE_INFINITY),
            },
          });
        for (let i = 0, r = t.length; i < r; i++) {
          let n = new tl(t[i], this);
          n.bbox.ll.x.isLessThan(this.bbox.ll.x) &&
            (this.bbox.ll.x = n.bbox.ll.x),
            n.bbox.ll.y.isLessThan(this.bbox.ll.y) &&
              (this.bbox.ll.y = n.bbox.ll.y),
            n.bbox.ur.x.isGreaterThan(this.bbox.ur.x) &&
              (this.bbox.ur.x = n.bbox.ur.x),
            n.bbox.ur.y.isGreaterThan(this.bbox.ur.y) &&
              (this.bbox.ur.y = n.bbox.ur.y),
            this.polys.push(n);
        }
        this.isSubject = e;
      }
      getSweepEvents() {
        let t = [];
        for (let e = 0, i = this.polys.length; e < i; e++) {
          let r = this.polys[e].getSweepEvents();
          for (let n = 0, a = r.length; n < a; n++) t.push(r[n]);
        }
        return t;
      }
    },
    el = class or {
      constructor(e) {
        z(this, "events");
        z(this, "poly");
        z(this, "_isExteriorRing");
        z(this, "_enclosingRing");
        this.events = e;
        for (let i = 0, r = e.length; i < r; i++) e[i].segment.ringOut = this;
        this.poly = null;
      }
      static factory(e) {
        let i = [];
        for (let r = 0, n = e.length; r < n; r++) {
          let a = e[r];
          if (!a.isInResult() || a.ringOut) continue;
          let s = null,
            o = a.leftSE,
            l = a.rightSE,
            u = [o],
            p = o.point,
            c = [];
          for (; (s = o), (o = l), u.push(o), o.point !== p; )
            for (;;) {
              let b = o.getAvailableLinkedEvents();
              if (b.length === 0) {
                let F = u[0].point,
                  O = u[u.length - 1].point;
                throw new Error(
                  `Unable to complete output ring starting at [${F.x}, ${F.y}]. Last matching segment found ends at [${O.x}, ${O.y}].`
                );
              }
              if (b.length === 1) {
                l = b[0].otherSE;
                break;
              }
              let x = null;
              for (let F = 0, O = c.length; F < O; F++)
                if (c[F].point === o.point) {
                  x = F;
                  break;
                }
              if (x !== null) {
                let F = c.splice(x)[0],
                  O = u.splice(F.index);
                O.unshift(O[0].otherSE), i.push(new or(O.reverse()));
                continue;
              }
              c.push({ index: u.length, point: o.point });
              let w = o.getLeftmostComparator(s);
              l = b.sort(w)[0].otherSE;
              break;
            }
          i.push(new or(u));
        }
        return i;
      }
      getGeom() {
        let e = this.events[0].point,
          i = [e];
        for (let u = 1, p = this.events.length - 1; u < p; u++) {
          let c = this.events[u].point,
            b = this.events[u + 1].point;
          Pt.orient(c, e, b) !== 0 && (i.push(c), (e = c));
        }
        if (i.length === 1) return null;
        let r = i[0],
          n = i[1];
        Pt.orient(r, e, n) === 0 && i.shift(), i.push(i[0]);
        let a = this.isExteriorRing() ? 1 : -1,
          s = this.isExteriorRing() ? 0 : i.length - 1,
          o = this.isExteriorRing() ? i.length : -1,
          l = [];
        for (let u = s; u != o; u += a)
          l.push([i[u].x.toNumber(), i[u].y.toNumber()]);
        return l;
      }
      isExteriorRing() {
        if (this._isExteriorRing === void 0) {
          let e = this.enclosingRing();
          this._isExteriorRing = e ? !e.isExteriorRing() : !0;
        }
        return this._isExteriorRing;
      }
      enclosingRing() {
        return (
          this._enclosingRing === void 0 &&
            (this._enclosingRing = this._calcEnclosingRing()),
          this._enclosingRing
        );
      }
      _calcEnclosingRing() {
        var n, a;
        let e = this.events[0];
        for (let s = 1, o = this.events.length; s < o; s++) {
          let l = this.events[s];
          Bt.compare(e, l) > 0 && (e = l);
        }
        let i = e.segment.prevInResult(),
          r = i ? i.prevInResult() : null;
        for (;;) {
          if (!i) return null;
          if (!r) return i.ringOut;
          if (r.ringOut !== i.ringOut)
            return ((n = r.ringOut) == null ? void 0 : n.enclosingRing()) !==
              i.ringOut
              ? i.ringOut
              : (a = i.ringOut) == null
              ? void 0
              : a.enclosingRing();
          (i = r.prevInResult()), (r = i ? i.prevInResult() : null);
        }
      }
    },
    Wr = class {
      constructor(t) {
        z(this, "exteriorRing");
        z(this, "interiorRings");
        (this.exteriorRing = t), (t.poly = this), (this.interiorRings = []);
      }
      addInterior(t) {
        this.interiorRings.push(t), (t.poly = this);
      }
      getGeom() {
        let t = this.exteriorRing.getGeom();
        if (t === null) return null;
        let e = [t];
        for (let i = 0, r = this.interiorRings.length; i < r; i++) {
          let n = this.interiorRings[i].getGeom();
          n !== null && e.push(n);
        }
        return e;
      }
    },
    il = class {
      constructor(t) {
        z(this, "rings");
        z(this, "polys");
        (this.rings = t), (this.polys = this._composePolys(t));
      }
      getGeom() {
        let t = [];
        for (let e = 0, i = this.polys.length; e < i; e++) {
          let r = this.polys[e].getGeom();
          r !== null && t.push(r);
        }
        return t;
      }
      _composePolys(t) {
        var i;
        let e = [];
        for (let r = 0, n = t.length; r < n; r++) {
          let a = t[r];
          if (!a.poly)
            if (a.isExteriorRing()) e.push(new Wr(a));
            else {
              let s = a.enclosingRing();
              (s != null && s.poly) || e.push(new Wr(s)),
                (i = s == null ? void 0 : s.poly) == null || i.addInterior(a);
            }
        }
        return e;
      }
    },
    rl = class {
      constructor(t, e = qe.compare) {
        z(this, "queue");
        z(this, "tree");
        z(this, "segments");
        (this.queue = t), (this.tree = new ze(e)), (this.segments = []);
      }
      process(t) {
        let e = t.segment,
          i = [];
        if (t.consumedBy)
          return (
            t.isLeft ? this.queue.delete(t.otherSE) : this.tree.delete(e), i
          );
        t.isLeft && this.tree.add(e);
        let r = e,
          n = e;
        do r = this.tree.lastBefore(r);
        while (r != null && r.consumedBy != null);
        do n = this.tree.firstAfter(n);
        while (n != null && n.consumedBy != null);
        if (t.isLeft) {
          let a = null;
          if (r) {
            let o = r.getIntersection(e);
            if (
              o !== null &&
              (e.isAnEndpoint(o) || (a = o), !r.isAnEndpoint(o))
            ) {
              let l = this._splitSafely(r, o);
              for (let u = 0, p = l.length; u < p; u++) i.push(l[u]);
            }
          }
          let s = null;
          if (n) {
            let o = n.getIntersection(e);
            if (
              o !== null &&
              (e.isAnEndpoint(o) || (s = o), !n.isAnEndpoint(o))
            ) {
              let l = this._splitSafely(n, o);
              for (let u = 0, p = l.length; u < p; u++) i.push(l[u]);
            }
          }
          if (a !== null || s !== null) {
            let o = null;
            a === null
              ? (o = s)
              : s === null
              ? (o = a)
              : (o = Bt.comparePoints(a, s) <= 0 ? a : s),
              this.queue.delete(e.rightSE),
              i.push(e.rightSE);
            let l = e.split(o);
            for (let u = 0, p = l.length; u < p; u++) i.push(l[u]);
          }
          i.length > 0
            ? (this.tree.delete(e), i.push(t))
            : (this.segments.push(e), (e.prev = r));
        } else {
          if (r && n) {
            let a = r.getIntersection(n);
            if (a !== null) {
              if (!r.isAnEndpoint(a)) {
                let s = this._splitSafely(r, a);
                for (let o = 0, l = s.length; o < l; o++) i.push(s[o]);
              }
              if (!n.isAnEndpoint(a)) {
                let s = this._splitSafely(n, a);
                for (let o = 0, l = s.length; o < l; o++) i.push(s[o]);
              }
            }
          }
          this.tree.delete(e);
        }
        return i;
      }
      _splitSafely(t, e) {
        this.tree.delete(t);
        let i = t.rightSE;
        this.queue.delete(i);
        let r = t.split(e);
        return r.push(i), t.consumedBy === void 0 && this.tree.add(t), r;
      }
    },
    nl = class {
      constructor() {
        z(this, "type");
        z(this, "numMultiPolys");
      }
      run(t, e, i) {
        be.type = t;
        let r = [new Xr(e, !0)];
        for (let l = 0, u = i.length; l < u; l++) r.push(new Xr(i[l], !1));
        if (((be.numMultiPolys = r.length), be.type === "difference")) {
          let l = r[0],
            u = 1;
          for (; u < r.length; )
            Ii(r[u].bbox, l.bbox) !== null ? u++ : r.splice(u, 1);
        }
        if (be.type === "intersection")
          for (let l = 0, u = r.length; l < u; l++) {
            let p = r[l];
            for (let c = l + 1, b = r.length; c < b; c++)
              if (Ii(p.bbox, r[c].bbox) === null) return [];
          }
        let n = new ze(Bt.compare);
        for (let l = 0, u = r.length; l < u; l++) {
          let p = r[l].getSweepEvents();
          for (let c = 0, b = p.length; c < b; c++) n.add(p[c]);
        }
        let a = new rl(n),
          s = null;
        for (n.size != 0 && ((s = n.first()), n.delete(s)); s; ) {
          let l = a.process(s);
          for (let u = 0, p = l.length; u < p; u++) {
            let c = l[u];
            c.consumedBy === void 0 && n.add(c);
          }
          n.size != 0 ? ((s = n.first()), n.delete(s)) : (s = null);
        }
        Pt.reset();
        let o = el.factory(a.segments);
        return new il(o).getGeom();
      }
    },
    be = new nl(),
    Ce = be,
    al = (t, ...e) => Ce.run("union", t, e),
    sl = (t, ...e) => Ce.run("intersection", t, e),
    ol = (t, ...e) => Ce.run("difference", t, e);
  Pt.set;
  var Qr = class {
    constructor(t = [], e = ll) {
      if (
        ((this.data = t),
        (this.length = this.data.length),
        (this.compare = e),
        this.length > 0)
      )
        for (let i = (this.length >> 1) - 1; i >= 0; i--) this._down(i);
    }
    push(t) {
      this.data.push(t), this.length++, this._up(this.length - 1);
    }
    pop() {
      if (this.length === 0) return;
      let t = this.data[0],
        e = this.data.pop();
      return (
        this.length--, this.length > 0 && ((this.data[0] = e), this._down(0)), t
      );
    }
    peek() {
      return this.data[0];
    }
    _up(t) {
      let { data: e, compare: i } = this,
        r = e[t];
      for (; t > 0; ) {
        let n = (t - 1) >> 1,
          a = e[n];
        if (i(r, a) >= 0) break;
        (e[t] = a), (t = n);
      }
      e[t] = r;
    }
    _down(t) {
      let { data: e, compare: i } = this,
        r = this.length >> 1,
        n = e[t];
      for (; t < r; ) {
        let a = (t << 1) + 1,
          s = e[a],
          o = a + 1;
        if (
          (o < this.length && i(e[o], s) < 0 && ((a = o), (s = e[o])),
          i(s, n) >= 0)
        )
          break;
        (e[t] = s), (t = a);
      }
      e[t] = n;
    }
  };
  function ll(t, e) {
    return t < e ? -1 : t > e ? 1 : 0;
  }
  function tn(t, e) {
    return t.p.x > e.p.x
      ? 1
      : t.p.x < e.p.x
      ? -1
      : t.p.y !== e.p.y
      ? t.p.y > e.p.y
        ? 1
        : -1
      : 1;
  }
  function ul(t, e) {
    return t.rightSweepEvent.p.x > e.rightSweepEvent.p.x
      ? 1
      : t.rightSweepEvent.p.x < e.rightSweepEvent.p.x
      ? -1
      : t.rightSweepEvent.p.y !== e.rightSweepEvent.p.y
      ? t.rightSweepEvent.p.y < e.rightSweepEvent.p.y
        ? 1
        : -1
      : 1;
  }
  var en = class {
    constructor(t, e, i, r) {
      (this.p = { x: t[0], y: t[1] }),
        (this.featureId = e),
        (this.ringId = i),
        (this.eventId = r),
        (this.otherEvent = null),
        (this.isLeftEndpoint = null);
    }
    isSamePoint(t) {
      return this.p.x === t.p.x && this.p.y === t.p.y;
    }
  };
  function hl(t, e) {
    if (t.type === "FeatureCollection") {
      let i = t.features;
      for (let r = 0; r < i.length; r++) rn(i[r], e);
    } else rn(t, e);
  }
  var He = 0,
    Je = 0,
    $e = 0;
  function rn(t, e) {
    let i = t.type === "Feature" ? t.geometry : t,
      r = i.coordinates;
    (i.type === "Polygon" || i.type === "MultiLineString") && (r = [r]),
      i.type === "LineString" && (r = [[r]]);
    for (let n = 0; n < r.length; n++)
      for (let a = 0; a < r[n].length; a++) {
        let s = r[n][a][0],
          o = null;
        Je = Je + 1;
        for (let l = 0; l < r[n][a].length - 1; l++) {
          o = r[n][a][l + 1];
          let u = new en(s, He, Je, $e),
            p = new en(o, He, Je, $e + 1);
          (u.otherEvent = p),
            (p.otherEvent = u),
            tn(u, p) > 0
              ? ((p.isLeftEndpoint = !0), (u.isLeftEndpoint = !1))
              : ((u.isLeftEndpoint = !0), (p.isLeftEndpoint = !1)),
            e.push(u),
            e.push(p),
            (s = o),
            ($e = $e + 1);
        }
      }
    He = He + 1;
  }
  var pl = class {
    constructor(t) {
      (this.leftSweepEvent = t), (this.rightSweepEvent = t.otherEvent);
    }
  };
  function cl(t, e) {
    if (
      t === null ||
      e === null ||
      (t.leftSweepEvent.ringId === e.leftSweepEvent.ringId &&
        (t.rightSweepEvent.isSamePoint(e.leftSweepEvent) ||
          t.rightSweepEvent.isSamePoint(e.leftSweepEvent) ||
          t.rightSweepEvent.isSamePoint(e.rightSweepEvent) ||
          t.leftSweepEvent.isSamePoint(e.leftSweepEvent) ||
          t.leftSweepEvent.isSamePoint(e.rightSweepEvent)))
    )
      return !1;
    let i = t.leftSweepEvent.p.x,
      r = t.leftSweepEvent.p.y,
      n = t.rightSweepEvent.p.x,
      a = t.rightSweepEvent.p.y,
      s = e.leftSweepEvent.p.x,
      o = e.leftSweepEvent.p.y,
      l = e.rightSweepEvent.p.x,
      u = e.rightSweepEvent.p.y,
      p = (u - o) * (n - i) - (l - s) * (a - r),
      c = (l - s) * (r - o) - (u - o) * (i - s),
      b = (n - i) * (r - o) - (a - r) * (i - s);
    if (p === 0) return !1;
    let x = c / p,
      w = b / p;
    if (x >= 0 && x <= 1 && w >= 0 && w <= 1) {
      let F = i + x * (n - i),
        O = r + x * (a - r);
      return [F, O];
    }
    return !1;
  }
  function dl(t, e) {
    e = e || !1;
    let i = [],
      r = new Qr([], ul);
    for (; t.length; ) {
      let n = t.pop();
      if (n.isLeftEndpoint) {
        let a = new pl(n);
        for (let s = 0; s < r.data.length; s++) {
          let o = r.data[s];
          if (e && o.leftSweepEvent.featureId === n.featureId) continue;
          let l = cl(a, o);
          l !== !1 && i.push(l);
        }
        r.push(a);
      } else n.isLeftEndpoint === !1 && r.pop();
    }
    return i;
  }
  function gl(t, e) {
    let i = new Qr([], tn);
    return hl(t, i), dl(i, e);
  }
  var nn = gl;
  function Me(t) {
    let e = { type: "Feature" };
    return (e.geometry = t), e;
  }
  function Wt(t) {
    return t.type === "Feature" ? t.geometry : t;
  }
  function Gi(t) {
    return t && t.geometry && t.geometry.coordinates
      ? t.geometry.coordinates
      : t;
  }
  function ve(t, e = -1) {
    return (
      e > -1 &&
        ((t[0] = L.Util.formatNum(t[0], e)),
        (t[1] = L.Util.formatNum(t[1], e))),
      Me({ type: "Point", coordinates: t })
    );
  }
  function _l(t) {
    return Me({ type: "LineString", coordinates: t });
  }
  function ml(t) {
    return Me({ type: "MultiLineString", coordinates: t });
  }
  function Ni(t) {
    return Me({ type: "Polygon", coordinates: t });
  }
  function ji(t) {
    return Me({ type: "MultiPolygon", coordinates: t });
  }
  function fl(t) {
    return { type: "FeatureCollection", features: t };
  }
  function Ui(t, e) {
    let i = Wt(t),
      r = Wt(e),
      n = sl(i.coordinates, r.coordinates);
    return n.length === 0 ? null : n.length === 1 ? Ni(n[0]) : ji(n);
  }
  function an(t, e) {
    let i = Ui(t, e);
    return i ? !!i : zi(t, e);
  }
  function zi(t, e) {
    var r;
    let i = fl([e, t]);
    return !!((r = nn(i, !0)) != null && r.length);
  }
  function yl(t, e) {
    let i = Wt(t),
      r = Wt(e),
      n = al(i.coordinates, r.coordinates);
    return n.length === 0 ? null : n.length === 1 ? Ni(n[0]) : ji(n);
  }
  function Ll(t, e) {
    let i = Wt(t),
      r = Wt(e),
      n = ol(i.coordinates, r.coordinates);
    return n.length === 0 ? null : n.length === 1 ? Ni(n[0]) : ji(n);
  }
  function sn(t) {
    return Array.isArray(t) ? 1 + sn(t[0]) : -1;
  }
  function bl(t) {
    t instanceof L.Polyline && (t = t.toGeoJSON(15));
    let e = Gi(t),
      i = sn(e),
      r = [];
    return (
      i > 1
        ? e.forEach((n) => {
            r.push(_l(n));
          })
        : r.push(t),
      r
    );
  }
  function Cl(t) {
    let e = [];
    return (
      t.eachLayer((i) => {
        e.push(Gi(i.toGeoJSON(15)));
      }),
      ml(e)
    );
  }
  function Ml(t) {
    let e = Gi(t);
    return L.latLng(e[1], e[0]);
  }
  function vl(t) {
    let e = [];
    return (
      t.features &&
        t.features.forEach((i) => {
          e.push(Ml(i));
        }),
      e
    );
  }
  var Qt = Q(vt());
  function kl(t) {
    if (!t) throw new Error("geojson is required");
    var e = [];
    return (
      Si(t, function (i) {
        El(i, e);
      }),
      Ft(e)
    );
  }
  function El(t, e) {
    var i = [],
      r = t.geometry;
    if (r !== null) {
      switch (r.type) {
        case "Polygon":
          i = Et(r);
          break;
        case "LineString":
          i = [Et(r)];
      }
      i.forEach(function (n) {
        var a = xl(n, t.properties);
        a.forEach(function (s) {
          (s.id = e.length), e.push(s);
        });
      });
    }
  }
  function xl(t, e) {
    var i = [];
    return (
      t.reduce(function (r, n) {
        var a = ge([r, n], e);
        return (a.bbox = Bl(r, n)), i.push(a), n;
      }),
      i
    );
  }
  function Bl(t, e) {
    var i = t[0],
      r = t[1],
      n = e[0],
      a = e[1],
      s = i < n ? i : n,
      o = r < a ? r : a,
      l = i > n ? i : n,
      u = r > a ? r : a;
    return [s, o, l, u];
  }
  var Vi = kl,
    wl = Q(Tr(), 1);
  function Sl(t, e) {
    var i = {},
      r = [];
    if (
      (t.type === "LineString" && (t = Yt(t)),
      e.type === "LineString" && (e = Yt(e)),
      t.type === "Feature" &&
        e.type === "Feature" &&
        t.geometry !== null &&
        e.geometry !== null &&
        t.geometry.type === "LineString" &&
        e.geometry.type === "LineString" &&
        t.geometry.coordinates.length === 2 &&
        e.geometry.coordinates.length === 2)
    ) {
      var n = on(t, e);
      return n && r.push(n), Ft(r);
    }
    var a = (0, wl.default)();
    return (
      a.load(Vi(e)),
      _e(Vi(t), function (s) {
        _e(a.search(s), function (o) {
          var l = on(s, o);
          if (l) {
            var u = Et(l).join(",");
            i[u] || ((i[u] = !0), r.push(l));
          }
        });
      }),
      Ft(r)
    );
  }
  function on(t, e) {
    var i = Et(t),
      r = Et(e);
    if (i.length !== 2)
      throw new Error("<intersects> line1 must only contain 2 coordinates");
    if (r.length !== 2)
      throw new Error("<intersects> line2 must only contain 2 coordinates");
    var n = i[0][0],
      a = i[0][1],
      s = i[1][0],
      o = i[1][1],
      l = r[0][0],
      u = r[0][1],
      p = r[1][0],
      c = r[1][1],
      b = (c - u) * (s - n) - (p - l) * (o - a),
      x = (p - l) * (a - u) - (c - u) * (n - l),
      w = (s - n) * (a - u) - (o - a) * (n - l);
    if (b === 0) return null;
    var F = x / b,
      O = w / b;
    if (F >= 0 && F <= 1 && O >= 0 && O <= 1) {
      var I = n + F * (s - n),
        f = a + F * (o - a);
      return Xt([I, f]);
    }
    return null;
  }
  var wt = Sl,
    te = Q(gs()),
    Tl = Q(ms());
  function Ki(t, e, i) {
    e.forEach((r) => {
      let n = t.pm.Draw.Split._calcClosestLayer(r, [i]),
        a = i.getLatLngs(),
        { index: s } = L.PM.Utils.findDeepCoordIndex(a, r);
      if (s !== void 0) return;
      let {
        indexPath: o,
        parentPath: l,
        newIndex: u,
      } = L.PM.Utils._getIndexFromSegment(a, n.segment);
      (o.length > 1 ? (0, Qt.default)(a, l) : a).splice(u, 0, L.latLng(r));
    });
  }
  function ht(t, e) {
    return e
      ? t.findIndex((i) => (i ? L.latLng(i).equals(L.latLng(e)) : !1))
      : -1;
  }
  function ln(t, e) {
    let i = !1;
    return (
      t.getLatLngs().length > 1 &&
        t.getLatLngs().forEach((r, n) => {
          if (n === 0 || i) return;
          let a = L.polygon(r).toGeoJSON(15);
          yt(a, ve([e.lng, e.lat], 15)) && (i = !0);
        }),
      i
    );
  }
  function Pl(t, e, i, r) {
    let n = [],
      a = L.polyline([]),
      s = L.polyline([]);
    return (
      t.getLatLngs().forEach((o, l) => {
        if (
          (s.addLatLng(o),
          ((yt(i, ve([o.lng, o.lat], 15)) || s.getLatLngs().length < 2) &&
            l !== t.getLatLngs().length - 1) ||
            (e.getLatLngs().length > 1 &&
              l !== t.getLatLngs().length - 1 &&
              ln(e, o)))
        )
          return;
        (a = L.polyline(s.getLatLngs())), (s = L.polyline([o]));
        let u = wt(a.toGeoJSON(15), i);
        if (u.features.length < 2) return;
        let p = vl(u);
        Ki(r, p, e),
          Ki(r, p, a),
          p.sort((b, x) => ht(a.getLatLngs(), b) - ht(a.getLatLngs(), x));
        let c = [];
        for (let b = 0; b < p.length; b += 2)
          if (p[b] && p[b + 1]) {
            let x = p[b],
              w = p[b + 1];
            if (x.equals(w, 1e-8)) continue;
            let { parentPath: F } = L.PM.Utils.findDeepCoordIndex(
                e.getLatLngs(),
                x
              ),
              { parentPath: O } = L.PM.Utils.findDeepCoordIndex(
                e.getLatLngs(),
                w
              );
            F[0] === O[0] || F[0] < O[0] ? c.push([x, w]) : c.push([w, x]);
          }
        for (let b = 0; b < c.length; b += 1) {
          let x = a.getLatLngs();
          if (c.length > 1) {
            let f = a.getLatLngs().findIndex((S) => S.equals(c[b][0])),
              C = a.getLatLngs().findIndex((S) => S.equals(c[b][1])),
              { 0: M, 1: T } = f < C ? [f, C] : [C, f];
            M > 0 && (M -= 1), (T += 1);
            let k = (S) => p.find((h) => h.equals(S)) !== void 0;
            if (a.getLatLngs()[T] && k(a.getLatLngs()[T])) {
              let S = L.PM.Utils.calcMiddleLatLng(
                r,
                a.getLatLngs()[T - 1],
                a.getLatLngs()[T]
              );
              a.getLatLngs().splice(T, 0, S);
            }
            if (M > -1 && a.getLatLngs()[M] && k(a.getLatLngs()[M])) {
              let S = L.PM.Utils.calcMiddleLatLng(
                r,
                a.getLatLngs()[M],
                a.getLatLngs()[M + 1]
              );
              a.getLatLngs().splice(M, 0, S), (M += 1), (T += 1);
            }
            x = a.getLatLngs().slice(M, T + 1);
          }
          let w = L.polyline(x),
            { parentPath: F } = L.PM.Utils.findDeepCoordIndex(
              e.getLatLngs(),
              c[b][0]
            ),
            { parentPath: O } = L.PM.Utils.findDeepCoordIndex(
              e.getLatLngs(),
              c[b][1]
            ),
            I = F[0] !== O[0];
          ((F[0] > 0 || O[0] > 0) && c.length === 1) ||
            n.push({
              layer: w,
              intersections: [c[b][0], c[b][1]],
              mainLine: a,
              mainIntersections: c.flat(),
              useMain: I,
            });
        }
      }),
      n
    );
  }
  function un(t) {
    t.forEach((e, i) => {
      if (e.length > 1) {
        if (i === 0) return;
        e.reverse();
        let r = e.pop();
        e.unshift(r);
      }
    });
  }
  function Dl(t, e, i) {
    return t.filter((r) => {
      let n = r.useMain ? r.mainIntersections : r.intersections;
      if (!n) return !1;
      let { index: a } = L.PM.Utils.findDeepCoordIndex(n, e),
        { index: s } = L.PM.Utils.findDeepCoordIndex(n, i);
      return a !== void 0 && s !== void 0;
    });
  }
  function Ze(t, e) {
    return t.filter(({ intersections: i }) => {
      if (!i) return !1;
      let { index: r } = L.PM.Utils.findDeepCoordIndex(i, e);
      return r !== void 0;
    });
  }
  function qi(t) {
    return Array.isArray(t) ? t.forEach(qi, this) : (delete t.additional, !0);
  }
  function Al(t, e) {
    return t.filter((i) => {
      let r = JSON.parse(JSON.stringify(i));
      qi(r);
      let n = L.polygon(r);
      return yt(n.toGeoJSON(15), ve([e.lng, e.lat], 15));
    });
  }
  function Fl(t, e, i) {
    let r = t.mainLine.getLatLngs(),
      n = (0, te.default)(r, i, (a, s) => a.equals(s));
    return (
      n.length > 2 && (n = n.filter((a) => ht(t.intersections, a) > -1)),
      n.length <= 1 &&
        (n = (0, te.default)(t.intersections, i, (a, s) => a.equals(s))),
      n.filter((a) => !a.equals(e))
    );
  }
  function hn(t, e, i, r) {
    let n = (0, Qt.default)(i, r);
    if (r[0] > 0) {
      let s = (0, te.default)(t.intersections, n, (p, c) => p.equals(c)).find(
        (p) => !p.equals(e)
      );
      if (s !== void 0) return [s];
      let o = (0, te.default)(t.mainIntersections, n, (p, c) => p.equals(c));
      o.sort(
        (p, c) =>
          ht(t.mainLine.getLatLngs(), p) - ht(t.mainLine.getLatLngs(), c)
      );
      let l = ht(o, e),
        u = null;
      return (
        l % 2 === 0 ? l < o.length && (u = o[l + 1]) : l > 0 && (u = o[l - 1]),
        u || (u = e),
        [u]
      );
    }
    let a = (0, te.default)(t.intersections, n, (s, o) => s.equals(o)).filter(
      (s) => !s.equals(e)
    );
    return a.length === 0 ? Fl(t, e, n) : a;
  }
  function Ol(t, e, i, r) {
    if (!e || e.length <= 2) return !1;
    let n = e.filter((u) => u.additional !== !0),
      a = n[0],
      [s] = n.slice(-1),
      o = Dl(t, a, s),
      l = [];
    return (
      o.forEach((u) => {
        if (u.useMain) {
          let p = [];
          u.mainIntersections.forEach((c) => {
            let { parentPath: b } = L.PM.Utils.findDeepCoordIndex(r, c);
            b[0] === i[0] && p.push(c);
          }),
            (0, te.default)(u.mainIntersections, e, (c, b) => c.equals(b))
              .length === p.length && l.push(u);
        } else l.push(u);
      }),
      l.length > 0
    );
  }
  function Hi(t, e, i, r = 1, n, a) {
    let s;
    for (let o = i + r; o >= 0; o += r)
      if (!Ol(t, (0, Qt.default)(e, [o, ...n]), n, a)) {
        s = o;
        break;
      }
    return s;
  }
  function Dt(t, e, i) {
    let r = (0, Qt.default)(t, e.slice(0, -1));
    (r === void 0 || ht(r, i) === -1) && (0, Tl.default)(t, e, i);
  }
  function Rt(t, e, i) {
    let r = [t, ...e],
      n = (0, Qt.default)(i, r);
    return n ? r.push(n.length) : r.push(0), r;
  }
  function pn(t, e, i) {
    let r = t.getLatLngs(),
      n = i.pm.Draw.Split._calcClosestLayer(e[0], [t]),
      a = i.pm.Draw.Split._calcClosestLayer(e[1], [t]),
      s = L.PM.Utils._getIndexFromSegment(r, n.segment).indexB.index,
      o = L.PM.Utils._getIndexFromSegment(r, a.segment).indexB.index;
    return { lineIndexA: s, lineIndexB: o, lineCoords: r };
  }
  function cn(t, e) {
    return t.intersections.find((i) => !i.equals(e));
  }
  function dn(t, e) {
    return ht(t, e) > -1;
  }
  function Ye(t, e, i, r) {
    let n = [e],
      a = (0, Qt.default)(t, n);
    a ? n.push(a.length) : n.push(0), r.push(i), Dt(t, n, i);
  }
  function gn(t, e) {
    e !== 0 && t.indexOf(e) === -1 && t.push(e);
  }
  function Rl(t, e, i) {
    let r = ht(t.getLatLngs(), e),
      n = ht(t.getLatLngs(), i),
      { 0: a, 1: s } = r < n ? [r, n] : [n, r];
    return t.getLatLngs().slice(a + 1, s);
  }
  function Il(t, e) {
    let i = [];
    for (let r = 0; r < t.length; r += 1) i.push(t[(r + e) % t.length]);
    return i;
  }
  function N(t) {
    let e = L.PM.activeLang;
    return (0, de.default)(ce[e], t) || (0, de.default)(ce.en, t) || t;
  }
  function Ji(t) {
    for (let e = 0; e < t.length; e += 1) {
      let i = t[e];
      if (Array.isArray(i)) {
        if (Ji(i)) return !0;
      } else if (i != null && i !== "") return !0;
    }
    return !1;
  }
  function Xe(t) {
    return t.reduce((e, i) => {
      if (i.length !== 0) {
        let r = Array.isArray(i) ? Xe(i) : i;
        Array.isArray(r) ? r.length !== 0 && e.push(r) : e.push(r);
      }
      return e;
    }, []);
  }
  function Gl(t, e, i) {
    let r = { a: L.CRS.Earth.R, b: 63567523142e-4, f: 0.0033528106647474805 },
      { a: n, b: a, f: s } = r,
      o = t.lng,
      l = t.lat,
      u = i,
      p = Math.PI,
      c = (e * p) / 180,
      b = Math.sin(c),
      x = Math.cos(c),
      w = (1 - s) * Math.tan((l * p) / 180),
      F = 1 / Math.sqrt(1 + w * w),
      O = w * F,
      I = Math.atan2(w, x),
      f = F * b,
      C = 1 - f * f,
      M = (C * (n * n - a * a)) / (a * a),
      T = 1 + (M / 16384) * (4096 + M * (-768 + M * (320 - 175 * M))),
      k = (M / 1024) * (256 + M * (-128 + M * (74 - 47 * M))),
      S = u / (a * T),
      h = 2 * Math.PI,
      d,
      m,
      g;
    for (; Math.abs(S - h) > 1e-12; ) {
      (d = Math.cos(2 * I + S)), (m = Math.sin(S)), (g = Math.cos(S));
      let R =
        k *
        m *
        (d +
          (k / 4) *
            (g * (-1 + 2 * d * d) -
              (k / 6) * d * (-3 + 4 * m * m) * (-3 + 4 * d * d)));
      (h = S), (S = u / (a * T) + R);
    }
    let _ = O * m - F * g * x,
      y = Math.atan2(O * g + F * m * x, (1 - s) * Math.sqrt(f * f + _ * _)),
      v = Math.atan2(m * b, F * g - O * m * x),
      E = (s / 16) * C * (4 + s * (4 - 3 * C)),
      B = v - (1 - E) * s * f * (S + E * m * (d + E * g * (-1 + 2 * d * d))),
      P = o + (B * 180) / p,
      D = (y * 180) / p;
    return L.latLng(P, D);
  }
  function _n(t, e, i, r, n = !0) {
    let a,
      s,
      o,
      l = [];
    for (let u = 0; u < i; u += 1) {
      if (n)
        (a = (u * 360) / i + r),
          (s = Gl(t, a, e)),
          (o = L.latLng(s.lng, s.lat));
      else {
        let p = t.lat + Math.cos((2 * u * Math.PI) / i) * e,
          c = t.lng + Math.sin((2 * u * Math.PI) / i) * e;
        o = L.latLng(p, c);
      }
      l.push(o);
    }
    return l;
  }
  function Nl(t, e, i) {
    e = (e + 360) % 360;
    let r = Math.PI / 180,
      n = 180 / Math.PI,
      { R: a } = L.CRS.Earth,
      s = t.lng * r,
      o = t.lat * r,
      l = e * r,
      u = Math.sin(o),
      p = Math.cos(o),
      c = Math.cos(i / a),
      b = Math.sin(i / a),
      x = Math.asin(u * c + p * b * Math.cos(l)),
      w = s + Math.atan2(Math.sin(l) * b * p, c - u * Math.sin(x));
    w *= n;
    let F = w - 360,
      O = w < -180 ? w + 360 : w;
    return (w = w > 180 ? F : O), L.latLng([x * n, w]);
  }
  function $i(t, e, i) {
    let r = t.latLngToContainerPoint(e),
      n = t.latLngToContainerPoint(i),
      a = (Math.atan2(n.y - r.y, n.x - r.x) * 180) / Math.PI + 90;
    return (a += a < 0 ? 360 : 0), a;
  }
  function We(t, e, i, r) {
    let n = $i(t, e, i);
    return Nl(e, n, r);
  }
  function jl(t, e, i = "asc") {
    if (!e || Object.keys(e).length === 0) return (l, u) => l - u;
    let r = Object.keys(e),
      n,
      a = r.length - 1,
      s = {};
    for (; a >= 0; ) (n = r[a]), (s[n.toLowerCase()] = e[n]), (a -= 1);
    function o(l) {
      if (l instanceof L.Marker) return "Marker";
      if (l instanceof L.Circle) return "Circle";
      if (l instanceof L.CircleMarker) return "CircleMarker";
      if (l instanceof L.Rectangle) return "Rectangle";
      if (l instanceof L.Polygon) return "Polygon";
      if (l instanceof L.Polyline) return "Line";
    }
    return (l, u) => {
      let p, c;
      if (
        ((p = o(l.layer).toLowerCase()),
        (c = o(u.layer).toLowerCase()),
        !p || !c)
      )
        return 0;
      let b = p in s ? s[p] : Number.MAX_SAFE_INTEGER,
        x = c in s ? s[c] : Number.MAX_SAFE_INTEGER,
        w = 0;
      return b < x ? (w = -1) : b > x && (w = 1), i === "desc" ? w * -1 : w;
    };
  }
  function gt(t, e = t.getLatLngs()) {
    return t instanceof L.Polygon
      ? L.polygon(e).getLatLngs()
      : L.polyline(e).getLatLngs();
  }
  function mn(t, e) {
    var i, r, n, a;
    if (
      (r = (i = e.options.crs) == null ? void 0 : i.projection) != null &&
      r.MAX_LATITUDE
    ) {
      let s =
        (a = (n = e.options.crs) == null ? void 0 : n.projection) == null
          ? void 0
          : a.MAX_LATITUDE;
      t.lat = Math.max(Math.min(s, t.lat), -s);
    }
    return t;
  }
  function ee(t) {
    return (
      t.options.renderer ||
      (t._map &&
        (t._map._getPaneRenderer(t.options.pane) ||
          t._map.options.renderer ||
          t._map._renderer)) ||
      t._renderer
    );
  }
  function Ul(t, e, i) {
    let r = L.polygon(e.getLatLngs()),
      n = L.polyline(t.getLatLngs());
    if (n.getLatLngs().length < 2) return r;
    let a = L.polygon(r.getLatLngs());
    un(a.getLatLngs());
    let s = a.toGeoJSON(15),
      o = Pl(n, a, s, i),
      l = L.polygon(a.getLatLngs()).getLatLngs(),
      u = [],
      p = [],
      c = [],
      b = (w) => {
        if (Array.isArray(w[0])) return w.forEach(b, this);
        let F = w[0],
          { parentPath: O } = L.PM.Utils.findDeepCoordIndex(l, F),
          I = 0;
        if (O[0] > 0) {
          let C = -1,
            M = w[0];
          if (
            (w.forEach((T) => {
              Al(c, T).forEach((k) => {
                let S = c.indexOf(k);
                (C === -1 || C > S) &&
                  (Ze(o, T).length > 0 || ((C = S), (M = T)));
              });
            }),
            C > -1)
          ) {
            let T = ht(w, M);
            (w = Il(w, T)), (I = C);
          }
        }
        let f = L.featureGroup();
        return (
          f.addTo(i),
          w.forEach((C) => {
            let M = Ze(o, C),
              T = M.length > 0;
            M.forEach((S) => {
              f.addLayer(S.layer),
                f.addLayer(L.marker(S.intersections[0])),
                f.addLayer(L.marker(S.intersections[1]));
            });
            let { parentPath: k } = L.PM.Utils.findDeepCoordIndex(l, C);
            if ((Dt(p, Rt(I, k, p), C), Dt(c, Rt(I, k, c), C), T)) {
              if (M.length > 1) {
                let S = hn(M[0], C, l, k),
                  { index: h } = L.PM.Utils.findDeepCoordIndex(p, S[0]);
                h !== void 0 || M.reverse();
              }
              M.forEach((S) => {
                let h = hn(S, C, l, k),
                  d = !1;
                if (h.length > 0) {
                  let { index: _ } = L.PM.Utils.findDeepCoordIndex(p, h[0]);
                  d = _ !== void 0;
                }
                let m = [],
                  g = [];
                if (d) {
                  let {
                    lineIndexA: _,
                    lineIndexB: y,
                    lineCoords: v,
                  } = pn(S.layer, S.intersections, i);
                  if (_ + 1 !== y)
                    for (let B = _; B < y; B += 1)
                      yt(s, ve([v[B].lng, v[B].lat], 15)) && m.push(v[B]);
                  if (S.useMain) {
                    let B = S.mainIntersections[0],
                      P = S.mainIntersections[S.mainIntersections.length - 1],
                      {
                        lineIndexA: D,
                        lineIndexB: R,
                        lineCoords: G,
                      } = pn(S.mainLine, [B, P], i);
                    if (D + 1 !== R)
                      for (let j = D; j < R; j += 1)
                        ht(S.mainIntersections, G[j]) === -1 &&
                          ln(a, G[j]) &&
                          g.push(G[j]);
                  }
                  S.intersections[0].equals(C) && (m.reverse(), g.reverse()),
                    m.reverse(),
                    g.reverse(),
                    m.forEach((B) => {
                      (B.additional = !0), Dt(p, Rt(I, k, p), B);
                    }),
                    g.forEach((B) => {
                      Dt(c, Rt(I, k, c), B);
                    });
                  let E = -1;
                  I === 0 && (E = 1), (I = Hi(o, p, I, E, k, l));
                } else
                  (I = Hi(o, p, I, 1, k, l)),
                    k[0] > 0 &&
                      !(0, de.default)(p, [I, 0]) &&
                      (I = Hi(o, p, I, -2, k, l));
                d &&
                  (m.reverse(),
                  g.reverse(),
                  m.forEach((_) => {
                    (_.additional = !0), Dt(p, Rt(I, k, p), _);
                  }),
                  g.forEach((_) => {
                    Dt(c, Rt(I, k, c), _);
                  })),
                  Dt(p, Rt(I, k, p), C),
                  Dt(c, Rt(I, k, c), C);
              });
            }
            f.clearLayers();
          }),
          w
        );
      };
    b(l), (u = []);
    let x = L.featureGroup();
    return (
      p.forEach((w) => {
        let F = [];
        qi(w),
          w.forEach((O) => {
            F.push(O);
          }),
          u.push(F);
      }),
      u.forEach((w, F) => {
        if (w.length > 1) {
          let O = [],
            I = [],
            f = [],
            C = 0,
            M = (h, d, m, g) => {
              if (!d || !w[d]) return;
              let _ = L.polyline(w[d]).getLatLngs(),
                y = (0, de.default)(I, [C, 0]);
              ((h[0] === d[0] && g === 1) || (g !== 1 && h[0] !== d[0])) &&
                _.reverse();
              let { index: v } = L.PM.Utils.findDeepCoordIndex(_, m),
                E = _[(v + 0) % _.length];
              if (!(h[0] === d[0] && y.equals(E))) {
                Ye(I, C, E, f);
                for (let B = 1; B < _.length; B += 1) {
                  let P = _[(v + B) % _.length];
                  if (dn(f, P)) {
                    if (y.equals(P)) return;
                  } else {
                    Ye(I, C, P, f);
                    let D = Ze(o, P);
                    if (D.length > 0) {
                      let R = cn(D[0], P),
                        { parentPath: G } = L.PM.Utils.findDeepCoordIndex(w, R);
                      gn(O, d[0]),
                        Rl(D[0].layer, P, R).forEach((j) => {
                          Ye(I, C, j, f);
                        }),
                        M(h, G, R, g);
                      return;
                    }
                  }
                }
              }
            },
            T = (h) => {
              if (!dn(f, h) && f.length !== w.flat().length) {
                let d = Ze(o, h),
                  m = d.length > 0,
                  { parentPath: g } = L.PM.Utils.findDeepCoordIndex(w, h);
                if ((Ye(I, C, h, f), m)) {
                  let _ = cn(d[0], h),
                    { parentPath: y } = L.PM.Utils.findDeepCoordIndex(w, _);
                  if (!g || !y || g[0] === y[0]) return;
                  gn(O, y[0]);
                  let v = (0, de.default)(I, [C]).length;
                  h.equals(w[g][0]) &&
                    F === 0 &&
                    g[0] !== y[0] &&
                    v === 1 &&
                    (v = 2),
                    M(g, y, _, v),
                    (C += 1);
                }
              }
            };
          w[0].forEach((h) => {
            T(h);
          });
          let k = [],
            S = (h) => {
              if (Array.isArray(h[0])) {
                h.forEach((m) => S(m));
                return;
              }
              let d = !1;
              h.forEach((m) => {
                if (!d && ht(f, m) === -1) {
                  let { parentPath: g } = L.PM.Utils.findDeepCoordIndex(w, m),
                    _ = g[0];
                  k.indexOf(_) === -1 &&
                    O.indexOf(_) > -1 &&
                    (k.push(_), (d = !0));
                }
              });
            };
          f.length !== w.flat().length && S(w),
            k.forEach((h) => {
              w[h].forEach((d) => {
                T(d);
              });
            }),
            O.sort().reverse(),
            O.forEach((h) => {
              w.splice(h, 1);
            }),
            (w[0] = I.length === 1 ? I[0] : I);
        }
      }),
      u.forEach((w) => {
        if (w.length > 1) {
          let F = [],
            O = L.polygon(w[0]).toGeoJSON(15);
          w.forEach((I, f) => {
            let C = L.polygon(I).toGeoJSON(15);
            if (!yt(O, C)) {
              let M = !1;
              u.forEach((T) => {
                let k = L.polygon(T[0]).toGeoJSON(15);
                !M && yt(k, C) && (T.push(I), (M = !0), F.push(f));
              });
            }
          }),
            F.sort().reverse(),
            F.forEach((I) => {
              w.splice(I, 1);
            });
        }
      }),
      u.forEach((w) => {
        Array.isArray(w[0][0]) &&
          (w[0].slice(1).forEach((F) => {
            u.push(F);
          }),
          (w[0] = w[0].slice(0, 1)));
      }),
      u.forEach((w) => {
        let F = L.polygon(w);
        un(F.getLatLngs()), F.addTo(x);
      }),
      x
    );
  }
  var zl = {
      _globalUnionModeEnabled: !1,
      enableGlobalUnionMode() {
        this.globalDifferenceModeEnabled() &&
          this.disableGlobalDifferenceMode(),
          (this._globalUnionModeEnabled = !0),
          this.cleanupSelection(),
          this.enableSelectionTool(this._isRelevantForUnion),
          this._tooltip && this._tooltip.removeFrom(this.map),
          (this._tooltip = L.tooltip(this.map.getCenter(), {
            content: L.Util.template(N("tooltips.selectFirstLayerFor"), {
              action: "union",
            }),
            permanent: !0,
            offset: L.point(0, 10),
            direction: "bottom",
            opacity: 0.8,
          }).addTo(this.map)),
          this.map.on("mousemove", this._syncTooltip, this),
          this.map.on(
            "pm:selectionadd pm:selectionremove",
            this._layerUnionLayerSelected,
            this
          ),
          this.Toolbar.toggleButton("unionMode", this.globalUnionModeEnabled()),
          this._fireGlobalUnionModeToggled();
      },
      disableGlobalUnionMode() {
        (this._globalUnionModeEnabled = !1),
          this.disableSelectionTool(),
          this._tooltip && this._tooltip.removeFrom(this.map),
          this.map.off("mousemove", this._syncTooltip, this),
          this.map.off(
            "pm:selectionadd pm:selectionremove",
            this._layerUnionLayerSelected,
            this
          ),
          this.Toolbar.toggleButton("unionMode", this.globalUnionModeEnabled()),
          this._fireGlobalUnionModeToggled();
      },
      globalUnionModeEnabled() {
        return !!this._globalUnionModeEnabled;
      },
      toggleGlobalUnionMode() {
        this.globalUnionModeEnabled()
          ? this.disableGlobalUnionMode()
          : this.enableGlobalUnionMode();
      },
      _isRelevantForUnion(t) {
        return (
          t.pm &&
          (t instanceof L.Polygon || t instanceof L.Circle) &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowUnion
        );
      },
      _syncTooltip(t) {
        this._tooltip.setLatLng(t.latlng);
      },
      _layerUnionLayerSelected() {
        let t = this.getSelectedLayers();
        t.length === 0
          ? this._tooltip.setContent(
              L.Util.template(N("tooltips.selectFirstLayerFor"), {
                action: "union",
              })
            )
          : t.length === 1
          ? this._tooltip.setContent(
              L.Util.template(N("tooltips.selectSecondLayerFor"), {
                action: "union",
              })
            )
          : t.length === 2 &&
            (this.union(t[0], t[1]),
            this.cleanupSelection(),
            this._layerUnionLayerSelected());
      },
      union(t, e) {
        try {
          let i = t,
            r = e;
          if (
            (t instanceof L.Circle && (i = L.PM.Utils.circleToPolygon(t)),
            e instanceof L.Circle && (r = L.PM.Utils.circleToPolygon(e)),
            !(i instanceof L.Polygon) || !(r instanceof L.Polygon))
          )
            throw (
              (this.removeSelection(e),
              new Error(
                "Only instances of Polygons or Circles are allowed to merge"
              ))
            );
          let n = i.toGeoJSON(16),
            a = r.toGeoJSON(16);
          if (!an(n, a)) throw new Error("Polygons are not intersecting");
          let s = yl(n, a),
            o = L.GeoJSON.geometryToLayer(s);
          (t._pmTempLayer = !0),
            (e._pmTempLayer = !0),
            t.remove(),
            t.removeFrom(this.map.pm._getContainingLayer()),
            e.remove(),
            e.removeFrom(this.map.pm._getContainingLayer()),
            delete t._pmTempLayer,
            delete e._pmTempLayer,
            o.addTo(this.map.pm._getContainingLayer()),
            o.pm.addMeasurementTooltipToLayer(o),
            L.PM.Draw.prototype._addDrawnLayerProp.call(this, o),
            this._fireUnion(t, o, [t, e]),
            this._fireUnion(e, o, [t, e]),
            this._fireUnion(this.map, o, [t, e]),
            t.pm._fireEdit(),
            e.pm._fireEdit();
        } catch (i) {
          throw (this.removeSelection(e), i);
        }
      },
    },
    Vl = zl,
    Kl = {
      _globalDifferenceModeEnabled: !1,
      enableGlobalDifferenceMode() {
        this.globalUnionModeEnabled() && this.disableGlobalUnionMode(),
          (this._globalDifferenceModeEnabled = !0),
          this.cleanupSelection(),
          this.enableSelectionTool(this._isRelevantForDifference),
          this._tooltip && this._tooltip.removeFrom(this.map),
          (this._tooltip = L.tooltip(this.map.getCenter(), {
            content: L.Util.template(N("tooltips.selectFirstLayerFor"), {
              action: "difference",
            }),
            permanent: !0,
            offset: L.point(0, 10),
            direction: "bottom",
            opacity: 0.8,
          }).addTo(this.map)),
          this.map.on("mousemove", this._syncTooltip, this),
          this.map.on(
            "pm:selectionadd pm:selectionremove",
            this._layerDifferenceLayerSelected,
            this
          ),
          this.Toolbar.toggleButton(
            "differenceMode",
            this.globalDifferenceModeEnabled()
          ),
          this._fireGlobalDifferenceModeToggled();
      },
      disableGlobalDifferenceMode() {
        (this._globalDifferenceModeEnabled = !1),
          this.disableSelectionTool(),
          this._tooltip && this._tooltip.removeFrom(this.map),
          this.map.off("mousemove", this._syncTooltip, this),
          this.map.off(
            "pm:selectionadd pm:selectionremove",
            this._layerDifferenceLayerSelected,
            this
          ),
          this.Toolbar.toggleButton(
            "differenceMode",
            this.globalDifferenceModeEnabled()
          ),
          this._fireGlobalDifferenceModeToggled();
      },
      globalDifferenceModeEnabled() {
        return !!this._globalDifferenceModeEnabled;
      },
      toggleGlobalDifferenceMode() {
        this.globalDifferenceModeEnabled()
          ? this.disableGlobalDifferenceMode()
          : this.enableGlobalDifferenceMode();
      },
      _isRelevantForDifference(t) {
        return (
          t.pm &&
          (t instanceof L.Polygon || t instanceof L.Circle) &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowDifference
        );
      },
      _syncTooltip(t) {
        this._tooltip.setLatLng(t.latlng);
      },
      _layerDifferenceLayerSelected() {
        let t = this.getSelectedLayers();
        t.length === 0
          ? this._tooltip.setContent(
              L.Util.template(N("tooltips.selectFirstLayerFor"), {
                action: "difference",
              })
            )
          : t.length === 1
          ? this._tooltip.setContent(
              L.Util.template(N("tooltips.selectSecondLayerFor"), {
                action: "difference",
              })
            )
          : t.length === 2 &&
            (this.difference(t[0], t[1]),
            this.cleanupSelection(),
            this._layerDifferenceLayerSelected());
      },
      difference(t, e) {
        try {
          let i = t,
            r = e;
          if (
            (t instanceof L.Circle && (i = L.PM.Utils.circleToPolygon(t)),
            e instanceof L.Circle && (r = L.PM.Utils.circleToPolygon(e)),
            !(i instanceof L.Polygon) || !(r instanceof L.Polygon))
          )
            throw (
              (this.removeSelection(e),
              new Error(
                "Only instances of Polygons or Circles are allowed to subtract"
              ))
            );
          if (!an(i.toGeoJSON(16), r.toGeoJSON(16)))
            throw (
              (this.removeSelection(e),
              new Error("Polygons are not intersecting"))
            );
          let n = L.PM.Draw.Cut.prototype._cutLayer.call(this, r, i);
          if (!n)
            throw (
              (this.removeSelection(e), new Error("Subtracting not possible"))
            );
          let a = L.GeoJSON.geometryToLayer(n);
          (t._pmTempLayer = !0),
            (e._pmTempLayer = !0),
            t.remove(),
            t.removeFrom(this.map.pm._getContainingLayer()),
            e.remove(),
            e.removeFrom(this.map.pm._getContainingLayer()),
            delete t._pmTempLayer,
            delete e._pmTempLayer,
            a.addTo(this.map.pm._getContainingLayer()),
            a.pm.addMeasurementTooltipToLayer(a),
            L.PM.Draw.prototype._addDrawnLayerProp.call(this, a),
            this._fireDifference(t, a, [t, e]),
            this._fireDifference(e, a, [t, e]),
            this._fireDifference(this.map, a, [t, e]),
            t.pm._fireEdit(),
            e.pm._fireEdit();
        } catch (i) {
          throw (this.removeSelection(e), i);
        }
      },
    },
    ql = Kl,
    Hl = {
      _globalSendToBackModeEnabled: !1,
      enableGlobalSendToBackMode() {
        this.globalBringToFrontModeEnabled() &&
          this.disableGlobalBringToFrontMode(),
          (this._globalSendToBackModeEnabled = !0),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            this._isRelevantForSendToBack(t) &&
              t.on("click", this.sendToBack, this);
          }),
          this.throttledReInitSendToBack ||
            (this.throttledReInitSendToBack = L.Util.throttle(
              this.handleLayerAdditionInGlobalSendToBackMode,
              100,
              this
            )),
          (this._addedLayersSendToBack = {}),
          this.map.on("layeradd", this._layerAddedSendToBack, this),
          this.map.on("layeradd", this.throttledReInitSendToBack, this),
          this.Toolbar.toggleButton(
            "sendToBackMode",
            this.globalSendToBackModeEnabled()
          ),
          this._fireGlobalSendToBackModeToggled();
      },
      disableGlobalSendToBackMode() {
        (this._globalSendToBackModeEnabled = !1),
          this.map.eachLayer((t) => {
            t.off("click", this.sendToBack, this);
          }),
          this.map.off("layeradd", this._layerAddedSendToBack, this),
          this.map.off("layeradd", this.throttledReInitSendToBack, this),
          this.Toolbar.toggleButton(
            "sendToBackMode",
            this.globalSendToBackModeEnabled()
          ),
          this._fireGlobalSendToBackModeToggled();
      },
      globalSendToBackModeEnabled() {
        return !!this._globalSendToBackModeEnabled;
      },
      toggleGlobalSendToBackMode() {
        this.globalSendToBackModeEnabled()
          ? this.disableGlobalSendToBackMode()
          : this.enableGlobalSendToBackMode();
      },
      _isRelevantForSendToBack(t) {
        return (
          t.pm &&
          (t instanceof L.Path || t instanceof L.ImageOverlay) &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer
        );
      },
      handleLayerAdditionInGlobalSendToBackMode() {
        let t = this._addedLayersSendToBack;
        if (
          ((this._addedLayersSendToBack = {}),
          this.globalSendToBackModeEnabled())
        )
          for (let e in t) {
            let i = t[e];
            this._isRelevantForSendToBack(i) &&
              i.on("click", this.sendToBack, this);
          }
      },
      _layerAddedSendToBack({ layer: t }) {
        this._addedLayersSendToBack[L.stamp(t)] = t;
      },
      sendToBack(t) {
        let e = t.target;
        e && e.bringToBack && e.bringToBack();
      },
    },
    Jl = Hl,
    $l = {
      _globalBringToFrontModeEnabled: !1,
      enableGlobalBringToFrontMode() {
        this.globalSendToBackModeEnabled() &&
          this.disableGlobalSendToBackMode(),
          (this._globalBringToFrontModeEnabled = !0),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            this._isRelevantForBringToFront(t) &&
              t.on("click", this.bringToFront, this);
          }),
          this.throttledReInitBringToFront ||
            (this.throttledReInitBringToFront = L.Util.throttle(
              this.handleLayerAdditionInGlobalBringToFrontMode,
              100,
              this
            )),
          (this._addedLayersBringToFront = {}),
          this.map.on("layeradd", this._layerAddedBringToFront, this),
          this.map.on("layeradd", this.throttledReInitBringToFront, this),
          this.Toolbar.toggleButton(
            "bringToFrontMode",
            this.globalBringToFrontModeEnabled()
          ),
          this._fireGlobalBringToFrontModeToggled();
      },
      disableGlobalBringToFrontMode() {
        (this._globalBringToFrontModeEnabled = !1),
          this.map.eachLayer((t) => {
            t.off("click", this.bringToFront, this);
          }),
          this.map.off("layeradd", this._layerAddedBringToFront, this),
          this.map.off("layeradd", this.throttledReInitBringToFront, this),
          this.Toolbar.toggleButton(
            "bringToFrontMode",
            this.globalBringToFrontModeEnabled()
          ),
          this._fireGlobalBringToFrontModeToggled();
      },
      globalBringToFrontModeEnabled() {
        return !!this._globalBringToFrontModeEnabled;
      },
      toggleGlobalBringToFrontMode() {
        this.globalBringToFrontModeEnabled()
          ? this.disableGlobalBringToFrontMode()
          : this.enableGlobalBringToFrontMode();
      },
      _isRelevantForBringToFront(t) {
        return (
          t.pm &&
          (t instanceof L.Path || t instanceof L.ImageOverlay) &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer
        );
      },
      handleLayerAdditionInGlobalBringToFrontMode() {
        let t = this._addedLayersBringToFront;
        if (
          ((this._addedLayersBringToFront = {}),
          this.globalBringToFrontModeEnabled())
        )
          for (let e in t) {
            let i = t[e];
            this._isRelevantForBringToFront(i) &&
              i.on("click", this.bringToFront, this);
          }
      },
      _layerAddedBringToFront({ layer: t }) {
        this._addedLayersBringToFront[L.stamp(t)] = t;
      },
      bringToFront(t) {
        let e = t.target;
        e && e.bringToFront && e.bringToFront();
      },
    },
    Zl = $l,
    Yl = {
      _globalCopyLayerModeEnabled: !1,
      enableGlobalCopyLayerMode() {
        (this._previewCopyLayer = null),
          (this._layerToCopy = null),
          (this._globalCopyLayerModeEnabled = !0),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            this._isRelevantForCopyLayer(t) &&
              t.on("click", this._startCopyLayer, this);
          }),
          this.throttledReInitCopyLayer ||
            (this.throttledReInitCopyLayer = L.Util.throttle(
              this.handleLayerAdditionInGlobalCopyLayerMode,
              100,
              this
            )),
          (this._addedLayersCopy = {}),
          this.map.on("layeradd", this._layerAddedCopyLayer, this),
          this.map.on("layeradd", this.throttledReInitCopyLayer, this),
          this.Toolbar.toggleButton(
            "copyLayerMode",
            this.globalCopyLayerModeEnabled()
          ),
          this._fireGlobalCopyLayerModeToggled();
      },
      disableGlobalCopyLayerMode() {
        (this._globalCopyLayerModeEnabled = !1),
          this._previewCopyLayer && this._previewCopyLayer.remove(),
          (this._previewCopyLayer = null),
          (this._layerToCopy = null),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            this._isRelevantForCopyLayer(t) &&
              t.off("click", this._startCopyLayer, this);
          }),
          this.map.off("layeradd", this._layerAddedCopyLayer, this),
          this.map.off("layeradd", this.throttledReInitCopyLayer, this),
          this.map.off("mousemove", this._moveLayerWithMousemove, this),
          this.map.off("click", this._placeCopiedLayer, this),
          this.Toolbar.toggleButton(
            "copyLayerMode",
            this.globalCopyLayerModeEnabled()
          ),
          this._fireGlobalCopyLayerModeToggled();
      },
      globalCopyLayerModeEnabled() {
        return !!this._globalCopyLayerModeEnabled;
      },
      toggleGlobalCopyLayerMode() {
        this.globalCopyLayerModeEnabled()
          ? this.disableGlobalCopyLayerMode()
          : this.enableGlobalCopyLayerMode();
      },
      _isRelevantForCopyLayer(t) {
        return (
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          ((t.pm && t.pm.options.allowCopyLayer) || !t.pm)
        );
      },
      handleLayerAdditionInGlobalCopyLayerMode() {
        let t = this._addedLayersCopy;
        if (((this._addedLayersCopy = {}), this.globalCopyLayerModeEnabled()))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForCopyLayer(i) &&
              i.on("click", this._startCopyLayer, this);
          }
      },
      _layerAddedCopyLayer({ layer: t }) {
        this._addedLayersCopy[L.stamp(t)] = t;
      },
      _startCopyLayer(t) {
        if (this._layerToCopy) return;
        let e = t.target;
        this._layerToCopy = e;
        let i = L.PM.Utils.copyLayer(e);
        i &&
          ((i.options.pmIgnore = !1),
          i.addTo(this.map),
          i.unbindTooltip(),
          i.pm.setOptions(this.map.pm.getGlobalOptions()),
          i instanceof L.Marker &&
            i.getElement() &&
            (i.getElement().style.pointerEvents = "none"),
          (this._previewCopyLayer = i),
          this.map.on("mousemove", this._moveLayerWithMousemove, this),
          this.map.on("click", this._placeCopiedLayer, this));
      },
      _moveLayerWithMousemove(t) {
        L.PM.Utils.moveLayerTo(this._previewCopyLayer, t.latlng),
          this._previewCopyLayer.pm.checkCollision(
            this._previewCopyLayer,
            this._previewCopyLayer
          );
      },
      _placeCopiedLayer(t) {
        if (
          !this._previewCopyLayer.pm.checkCollision(
            this._previewCopyLayer,
            this._previewCopyLayer
          )
        )
          return;
        let e = L.PM.Utils.copyLayer(this._layerToCopy);
        L.PM.Utils.moveLayerTo(e, t.latlng),
          this.map.pm.Draw._addDrawnLayerProp(e),
          e.pm &&
            (this._layerToCopy.pm &&
              (e.pm.setOptions(this._layerToCopy.pm.getOptions()),
              (e.pm._shape = this._layerToCopy.pm.getShape())),
            (e.pm._map = this.map)),
          e.addTo(this.map.pm._getContainingLayer()),
          this._fireCopyLayer(this.map, this._layerToCopy, e);
      },
      resetCopyLayerMode() {
        this.disableGlobalCopyLayerMode(), this.enableGlobalCopyLayerMode();
      },
    },
    Xl = Yl,
    fn = Q(vt()),
    Wl = {
      _globalLineSimplificationModeEnabled: !1,
      activeLineSimplificationLayers: [],
      enableGlobalLineSimplificationMode() {
        this._globalLineSimplificationModeEnabled &&
          this.disableGlobalLineSimplificationMode(),
          (this._globalLineSimplificationModeEnabled = !0),
          this.Toolbar.toggleButton(
            "lineSimplificationMode",
            this.globalLineSimplificationModeEnabled()
          ),
          L.PM.Utils.findLayers(this.map).forEach((t) => {
            this._isRelevantForLineSimplification(t) &&
              this._initMarkersOnLayer(t);
          }),
          this.throttledReInitLineSimplification ||
            (this.throttledReInitLineSimplification = L.Util.throttle(
              this.handleLayerAdditionInGlobalLineSimplificationMode,
              100,
              this
            )),
          (this._addedLayersLineSimplification = {}),
          this.map.on("layeradd", this._layerAddedLineSimplification, this),
          this.map.on("layeradd", this.throttledReInitLineSimplification, this),
          this._fireGlobalLineSimplificationModeToggled(!0);
      },
      disableGlobalLineSimplificationMode() {
        var t;
        (this._globalLineSimplificationModeEnabled = !1),
          this.activeLineSimplificationLayers.forEach((e) => {
            (e.pm._markers = []),
              e.pm._markerGroup && e.pm._markerGroup.clearLayers(),
              this.map.removeLayer(e.pm._markerGroup);
          }),
          (this.activeLineSimplificationLayers = []),
          this._oldPathMarkers &&
            this._oldPathMarkers.forEach((e) => {
              var i;
              (i = e._icon) == null ||
                i.classList.remove("marker-line-simplification");
            }),
          (this._oldPathMarkers = null),
          this._firstSelectedVertex &&
            ((t = this._firstSelectedVertex._icon) == null ||
              t.classList.remove("marker-line-simplification")),
          (this._firstSelectedVertex = null),
          this.map.off("layeradd", this._layerAddedLineSimplification, this),
          this.map.off(
            "layeradd",
            this.throttledReInitLineSimplification,
            this
          ),
          this.Toolbar.toggleButton(
            "lineSimplificationMode",
            this.globalLineSimplificationModeEnabled()
          ),
          this._fireGlobalLineSimplificationModeToggled(!1);
      },
      globalLineSimplificationModeEnabled() {
        return this._globalLineSimplificationModeEnabled;
      },
      toggleGlobalLineSimplificationMode() {
        this.globalLineSimplificationModeEnabled()
          ? this.disableGlobalLineSimplificationMode()
          : this.enableGlobalLineSimplificationMode();
      },
      handleLayerAdditionInGlobalLineSimplificationMode() {
        let t = this._addedLayersLineSimplification;
        if (
          ((this._addedLayersLineSimplification = {}),
          this.globalLineSimplificationModeEnabled())
        )
          for (let e in t) {
            let i = t[e];
            this._isRelevantForLineSimplification(i) &&
              this._initMarkersOnLayer(i);
          }
      },
      _layerAddedLineSimplification({ layer: t }) {
        this._addedLayersLineSimplification[L.stamp(t)] = t;
      },
      _isRelevantForLineSimplification(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          t instanceof L.Polyline &&
          !(t instanceof L.Rectangle) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowLineSimplification
        );
      },
      _createMarker(t, e) {
        let i = new L.Marker(t, {
          draggable: !1,
          icon: L.divIcon({ className: "marker-icon" }),
        });
        return (
          (i.options.pane =
            (this.map.pm.globalOptions.panes &&
              this.map.pm.globalOptions.panes.vertexPane) ||
            "markerPane"),
          (i._pmTempLayer = !0),
          e.pm._markerGroup.addLayer(i),
          (i._layer = e),
          i.on("click", this._onVertexClick, this),
          i.on("mouseover", this._onMouseoverSimplifyPathPreview, this),
          i.on("mouseout", this._onMouseoverSimplifyPathPreview, this),
          i
        );
      },
      _initMarkersOnLayer(t) {
        this.activeLineSimplificationLayers.push(t),
          t.pm.disable(),
          (t.pm._map = this.map),
          (t.pm._layer = t),
          (t.pm._outlineLayer = L.polyline([], {
            pmIgnore: !0,
            stroke: !1,
            fill: !1,
          })),
          (t.pm._outlineLayer._pmTempLayer = !0);
        let e = t.getLatLngs();
        t.pm._markerGroup && t.pm._markerGroup.clearLayers(),
          (t.pm._markerGroup = new L.FeatureGroup()),
          (t.pm._markerGroup._pmTempLayer = !0);
        let i = (r) =>
          Array.isArray(r[0])
            ? r.map(i, this)
            : r.map((n) => this._createMarker(n, t));
        (t.pm._markers = i(e)),
          t.pm.filterMarkerGroup(),
          t.off("pm:vertexremoved", t.pm._initMarkers, t.pm),
          this.map.addLayer(t.pm._markerGroup);
      },
      _onMouseoverSimplifyPathPreview(t) {
        var e;
        if (this._oldPathMarkers) {
          this._oldPathMarkers.forEach((r) => {
            var n;
            (n = r._icon) == null ||
              n.classList.remove("marker-line-simplification");
          });
          let i = this._firstSelectedVertex._layer;
          i.pm.isRed &&
            i.pm.cachedColor &&
            (i.setStyle({ color: i.pm.cachedColor }), (i.pm.isRed = !1)),
            i.pm._setColorOfCollisionLayer(i, !1);
        }
        if (this._firstSelectedVertex) {
          (e = this._firstSelectedVertex._icon) == null ||
            e.classList.add("marker-line-simplification");
          let i = t.target;
          if (
            this._firstSelectedVertex._layer === i._layer &&
            t.type === "mouseover"
          ) {
            let r = this._simplifyVertices(
              this._firstSelectedVertex,
              i,
              this._firstSelectedVertex._layer,
              !1
            );
            r &&
              (r.push(i),
              r.forEach((n) => {
                var a;
                (a = n._icon) == null ||
                  a.classList.add("marker-line-simplification");
              }),
              (this._oldPathMarkers = r));
          }
        }
      },
      _onVertexClick(t) {
        var i;
        let e = t.target;
        if (!this._firstSelectedVertex)
          (this._firstSelectedVertex = e),
            (i = e._icon) == null ||
              i.classList.add("marker-line-simplification");
        else if (this._firstSelectedVertex === e) this._clearupMarkers();
        else if (this._firstSelectedVertex._layer !== e._layer)
          console.error(
            "End marker is not on the same layer as the start marker!"
          );
        else {
          let r = this._firstSelectedVertex._layer;
          !r.pm.isRed &&
            !r._pmHasCollision &&
            this._simplifyVertices(
              this._firstSelectedVertex,
              e,
              this._firstSelectedVertex._layer
            ) &&
            this._clearupMarkers();
        }
      },
      _clearupMarkers() {
        var e;
        this._oldPathMarkers &&
          this._oldPathMarkers.forEach((i) => {
            var r;
            (r = i._icon) == null ||
              r.classList.remove("marker-line-simplification");
          });
        let t = this._firstSelectedVertex._layer;
        t.pm.isRed &&
          t.pm.cachedColor &&
          (t.setStyle({ color: t.pm.cachedColor }), (t.pm.isRed = !1)),
          t.pm._setColorOfCollisionLayer(t, !1),
          (e = this._firstSelectedVertex._icon) == null ||
            e.classList.remove("marker-line-simplification"),
          (this._firstSelectedVertex = null),
          (this._oldPathMarkers = null);
      },
      _simplifyVertices(t, e, i, r = !0) {
        var c, b, x;
        let n = !1,
          a = i.pm._markers,
          { indexPath: s, parentPath: o } = L.PM.Utils.findDeepMarkerIndex(
            a,
            t
          ),
          l = s.length > 1 ? (0, fn.default)(a, o) : a,
          u = l.indexOf(t),
          p = l.indexOf(e);
        if (u === -1)
          return (
            r &&
              console.error("Start marker has no connection with the layer", t),
            null
          );
        if (p === -1)
          return (
            r &&
              console.error(
                "End marker is not in the same ring as the start marker",
                e
              ),
            null
          );
        {
          p < u && ([p, u] = [u, p]);
          let w = [],
            F = 0,
            O = [],
            I = 0;
          if (i instanceof L.Polygon && l.length === 3) {
            for (let f = 0; f < l.length; f += 1) w.push(l[f]);
            I = 1;
          } else {
            if (i instanceof L.Polygon) {
              for (let f = p; f < l.length; f += 1)
                O.length > 0 &&
                  (I += this.map.distance(
                    O[O.length - 1].getLatLng(),
                    l[f].getLatLng()
                  )),
                  O.push(l[f]);
              for (let f = 0; f < u + 1; f += 1)
                O.length > 0 &&
                  (I += this.map.distance(
                    O[O.length - 1].getLatLng(),
                    l[f].getLatLng()
                  )),
                  O.push(l[f]);
            }
            for (let f = u; f < p + 1; f += 1)
              w.length > 0 &&
                (F += this.map.distance(
                  w[w.length - 1].getLatLng(),
                  l[f].getLatLng()
                )),
                w.push(l[f]);
          }
          if (
            (O.pop(),
            O.shift(),
            w.pop(),
            w.shift(),
            (n = i instanceof L.Polygon && F > I),
            this.globalOptions.allowSelfIntersection === !1 ||
              i.pm.options.allowSelfIntersection === !1 ||
              i.pm._isCollisionActive())
          ) {
            let f = L.PM.Utils.copyLayer(i);
            f.setStyle({ stroke: !1, fill: !1 }),
              (f._pmTempLayer = !0),
              f.addTo(this.map),
              this._initMarkersOnLayer(f);
            let C = f.pm._markers,
              M = s.length > 1 ? (0, fn.default)(C, o) : C;
            (n ? O : w).forEach((T) => {
              let k = l.indexOf(T);
              f.pm._removeMarker({ target: M[k] });
            }),
              (b = (c = f.pm).hasSelfIntersection) != null && b.call(c)
                ? (i.pm.cachedColor || (i.pm.cachedColor = i.options.color),
                  i.setStyle({ color: "#f00000ff" }),
                  (i.pm.isRed = !0),
                  (r = !1))
                : i.pm.checkCollision(f, i)
                ? (i.pm.isRed &&
                    this.cachedColor &&
                    (i.setStyle({ color: i.pm.cachedColor }),
                    (i.pm.isRed = !1)),
                  i.pm._setColorOfCollisionLayer(i, !1))
                : (r = !1),
              (x = f.pm._markerGroup) == null || x.removeFrom(this.map),
              f.removeFrom(this.map);
          } else
            i.pm.isRed &&
              i.pm.cachedColor &&
              (i.setStyle({ color: i.pm.cachedColor }),
              (i.pm.isRed = !1),
              (i.pm.cachedColor = void 0)),
              i.pm._setColorOfCollisionLayer(i, !1);
          return (
            r &&
              (n ? O : w).forEach((f) => {
                i.pm._removeMarker({ target: f });
              }),
            i._map && r && this._initMarkersOnLayer(i),
            n ? O : w
          );
        }
      },
    },
    Ql = Wl,
    tu = {
      _customShapes: {},
      _customShapesToolbar: [],
      _customShapeEnabled: !1,
      enableCustomShapeDraw(t, e) {
        this.map.pm.Draw.CustomShape.enable(t, e);
      },
      disableCustomShapeDraw() {
        this.map.pm.Draw.CustomShape.disable();
      },
      customShapeDrawEnabled() {
        return this.map.pm.Draw.CustomShape.enabled();
      },
      addCustomShape(t, e, i) {
        this._customShapes[t] = { geojson: e, options: i };
      },
      removeCustomShape(t) {
        delete this._customShapes[t];
      },
      getCustomShapes() {
        return this._customShapes;
      },
      addCustomShapeToToolbar(t, e) {
        this._customShapesToolbar.push({ name: t, options: e }),
          this._updateCustomShapeToolbar();
      },
      removeCustomShapeFromToolbar(t) {
        let e = this._customShapesToolbar.findIndex((i) => i.name === t);
        e > -1 &&
          (this._customShapesToolbar.splice(e, 1),
          this._updateCustomShapeToolbar());
      },
      _updateCustomShapeToolbar() {
        let t = this._customShapesToolbar.map((e) => {
          let i = "";
          return (
            e.options.className
              ? (i = `<div class='pm-action-button-mode control-icon ${
                  e.options.className
                }' title='${e.options.title || i}' />`)
              : e.options.text
              ? (i = e.options.text)
              : (i = e.name),
            {
              name: e.name,
              text: i,
              title: e.options.title || i,
              onClick: () => {
                this.map.pm.enableCustomShapeDraw(e.name);
              },
            }
          );
        });
        t.push("finishMode"),
          this.map.pm.Toolbar.changeActionsOfControl("drawCustomShape", t);
      },
    },
    eu = tu,
    iu = Q(Ie()),
    ru = {
      _fireDrawStart(t = "Draw", e = {}) {
        this.__fire(
          this._map,
          "pm:drawstart",
          { shape: this._shape, workingLayer: this._layer },
          t,
          e
        );
      },
      _fireDrawEnd(t = "Draw", e = {}) {
        this.__fire(this._map, "pm:drawend", { shape: this._shape }, t, e);
      },
      _fireCreate(t, e = "Draw", i = {}) {
        this.__fire(
          this._map,
          "pm:create",
          { shape: this._shape, marker: t, layer: t },
          e,
          i
        );
      },
      _fireCenterPlaced(t = "Draw", e = {}) {
        let i = t === "Draw" ? this._layer : void 0,
          r = t !== "Draw" ? this._layer : void 0;
        this.__fire(
          this._layer,
          "pm:centerplaced",
          {
            shape: this._shape,
            workingLayer: i,
            layer: r,
            latlng: this._layer.getLatLng(),
          },
          t,
          e
        );
      },
      _fireCut(t, e, i, r = "Draw", n = {}) {
        this.__fire(
          t,
          "pm:cut",
          { shape: this._shape, layer: e, originalLayer: i },
          r,
          n
        );
      },
      _fireSplit(t, e, i, r, n = "Draw", a = {}) {
        this.__fire(
          t,
          "pm:split",
          { shape: this._shape, splitLayer: e, layers: i, originalLayer: r },
          n,
          a
        );
      },
      _fireUnion(t, e, i, r = "Edit", n = {}) {
        this.__fire(t, "pm:union", { resultLayer: e, mergedLayers: i }, r, n);
      },
      _fireDifference(t, e, i, r = "Edit", n = {}) {
        this.__fire(
          t,
          "pm:difference",
          { resultLayer: e, subtractedLayers: i },
          r,
          n
        );
      },
      _fireEdit(t = this._layer, e = "Edit", i = {}) {
        this.__fire(
          t,
          "pm:edit",
          { layer: this._layer, shape: this.getShape() },
          e,
          i
        );
      },
      _fireEnable(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:enable",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireDisable(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:disable",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireUpdate(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:update",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireMarkerDragStart(t, e = void 0, i = "Edit", r = {}) {
        this.__fire(
          this._layer,
          "pm:markerdragstart",
          {
            layer: this._layer,
            markerEvent: t,
            shape: this.getShape(),
            indexPath: e,
          },
          i,
          r
        );
      },
      _fireMarkerDrag(t, e = void 0, i = "Edit", r = {}) {
        this.__fire(
          this._layer,
          "pm:markerdrag",
          {
            layer: this._layer,
            markerEvent: t,
            shape: this.getShape(),
            indexPath: e,
          },
          i,
          r
        );
      },
      _fireMarkerDragEnd(t, e = void 0, i = void 0, r = "Edit", n = {}) {
        this.__fire(
          this._layer,
          "pm:markerdragend",
          {
            layer: this._layer,
            markerEvent: t,
            shape: this.getShape(),
            indexPath: e,
            intersectionReset: i,
          },
          r,
          n
        );
      },
      _fireDragStart(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:dragstart",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireDrag(t, e = "Edit", i = {}) {
        this.__fire(
          this._layer,
          "pm:drag",
          { ...t, shape: this.getShape() },
          e,
          i
        );
      },
      _fireDragEnd(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:dragend",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireDragEnable(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:dragenable",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireDragDisable(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:dragdisable",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireRemove(t, e = t, i = "Edit", r = {}) {
        this.__fire(t, "pm:remove", { layer: e, shape: this.getShape() }, i, r);
      },
      _fireVertexAdded(t, e, i, r = "Edit", n = {}) {
        this.__fire(
          this._layer,
          "pm:vertexadded",
          {
            layer: this._layer,
            workingLayer: this._layer,
            marker: t,
            indexPath: e,
            latlng: i,
            shape: this.getShape(),
          },
          r,
          n
        );
      },
      _fireVertexRemoved(t, e, i = "Edit", r = {}) {
        this.__fire(
          this._layer,
          "pm:vertexremoved",
          {
            layer: this._layer,
            marker: t,
            indexPath: e,
            shape: this.getShape(),
          },
          i,
          r
        );
      },
      _fireVertexClick(t, e, i = "Edit", r = {}) {
        this.__fire(
          this._layer,
          "pm:vertexclick",
          {
            layer: this._layer,
            markerEvent: t,
            indexPath: e,
            shape: this.getShape(),
          },
          i,
          r
        );
      },
      _fireIntersect(t, e = this._layer, i = "Edit", r = {}) {
        this.__fire(
          e,
          "pm:intersect",
          { layer: this._layer, intersection: t, shape: this.getShape() },
          i,
          r
        );
      },
      _fireLayerReset(t, e, i = "Edit", r = {}) {
        this.__fire(
          this._layer,
          "pm:layerreset",
          {
            layer: this._layer,
            markerEvent: t,
            indexPath: e,
            shape: this.getShape(),
          },
          i,
          r
        );
      },
      _fireChange(t, e = "Edit", i = {}) {
        this.__fire(
          this._layer,
          "pm:change",
          { layer: this._layer, latlngs: t, shape: this.getShape() },
          e,
          i
        );
      },
      _fireTextChange(t, e = "Edit", i = {}) {
        this.__fire(
          this._layer,
          "pm:textchange",
          { layer: this._layer, text: t, shape: this.getShape() },
          e,
          i
        );
      },
      _fireTextFocus(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:textfocus",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireTextBlur(t = "Edit", e = {}) {
        this.__fire(
          this._layer,
          "pm:textblur",
          { layer: this._layer, shape: this.getShape() },
          t,
          e
        );
      },
      _fireCopyLayer(t, e, i, r = "CopyLayer", n = {}) {
        var a;
        this.__fire(
          t,
          "pm:copylayer",
          {
            sourceLayer: e,
            newLayer: i,
            shape: (a = e.pm) == null ? void 0 : a.getShape(),
          },
          r,
          n
        );
      },
      _fireSnapDrag(t, e, i = "Snapping", r = {}) {
        this.__fire(t, "pm:snapdrag", e, i, r);
      },
      _fireSnap(t, e, i = "Snapping", r = {}) {
        this.__fire(t, "pm:snap", e, i, r);
      },
      _fireUnsnap(t, e, i = "Snapping", r = {}) {
        this.__fire(t, "pm:unsnap", e, i, r);
      },
      _fireRotationEnable(t, e, i = "Rotation", r = {}) {
        this.__fire(
          t,
          "pm:rotateenable",
          {
            layer: this._layer,
            helpLayer: this._rotatePoly,
            shape: this.getShape(),
          },
          i,
          r
        );
      },
      _fireRotationDisable(t, e = "Rotation", i = {}) {
        this.__fire(
          t,
          "pm:rotatedisable",
          { layer: this._layer, shape: this.getShape() },
          e,
          i
        );
      },
      _fireRotationStart(t, e, i = "Rotation", r = {}) {
        this.__fire(
          t,
          "pm:rotatestart",
          {
            layer: this._rotationLayer,
            helpLayer: this._layer,
            startAngle: this._startAngle,
            originLatLngs: e,
          },
          i,
          r
        );
      },
      _fireRotation(t, e, i, r = this._rotationLayer, n = "Rotation", a = {}) {
        this.__fire(
          t,
          "pm:rotate",
          {
            layer: r,
            helpLayer: this._layer,
            startAngle: this._startAngle,
            angle: r.pm.getAngle(),
            angleDiff: e,
            oldLatLngs: i,
            newLatLngs: r.getLatLngs(),
          },
          n,
          a
        );
      },
      _fireRotationEnd(t, e, i, r = "Rotation", n = {}) {
        this.__fire(
          t,
          "pm:rotateend",
          {
            layer: this._rotationLayer,
            helpLayer: this._layer,
            startAngle: e,
            angle: this._rotationLayer.pm.getAngle(),
            originLatLngs: i,
            newLatLngs: this._rotationLayer.getLatLngs(),
          },
          r,
          n
        );
      },
      _fireScaleEnable(t, e, i = "Scale", r = {}) {
        this.__fire(
          t,
          "pm:scaleenable",
          { layer: this._layer, helpLayer: this._scaleRect },
          i,
          r
        );
      },
      _fireScaleDisable(t, e = "Scale", i = {}) {
        this.__fire(t, "pm:scaledisable", { layer: this._layer }, e, i);
      },
      _fireScaleStart(t, e, i = "Scale", r = {}) {
        this.__fire(
          t,
          "pm:scalestart",
          { layer: this._scaleLayer, helpLayer: this._layer, originLatLngs: e },
          i,
          r
        );
      },
      _fireScale(t, e, i = "Scale", r = {}) {
        this.__fire(
          t,
          "pm:scale",
          {
            layer: this._scaleLayer,
            helpLayer: this._layer,
            oldLatLngs: e,
            newLatLngs: this._scaleLayer.getLatLngs(),
          },
          i,
          r
        );
      },
      _fireScaleEnd(t, e, i = "Scale", r = {}) {
        this.__fire(
          t,
          "pm:scaleend",
          {
            layer: this._scaleLayer,
            helpLayer: this._layer,
            originLatLngs: e,
            newLatLngs: this._scaleLayer.getLatLngs(),
          },
          i,
          r
        );
      },
      _fireAutoTraceEnable(t, e = "AutoTrace", i = {}) {
        this.__fire(t, "pm:autotracestart", {}, e, i);
      },
      _fireAutoTraceLineChange(t, e, i = "AutoTrace", r = {}) {
        this.__fire(t, "pm:autotracelinechange", { hintLatLngs: e }, i, r);
      },
      _fireAutoTraceDisable(t, e = "AutoTrace", i = {}) {
        this.__fire(t, "pm:autotraceend", {}, e, i);
      },
      _fireLassoSelect(t, e, i, r, n = "Lasso", a = {}) {
        this.__fire(
          t,
          "pm:lasso-select",
          { lassoCoords: e, selectionChangedLayers: i, selectedLayers: r },
          n,
          a
        );
      },
      _fireActionClick(t, e, i, r = "Toolbar", n = {}) {
        this.__fire(
          this._map,
          "pm:actionclick",
          { text: t.text, action: t, btnName: e, button: i },
          r,
          n
        );
      },
      _fireButtonClick(t, e, i = "Toolbar", r = {}) {
        this.__fire(
          this._map,
          "pm:buttonclick",
          { btnName: t, button: e },
          i,
          r
        );
      },
      _fireLangChange(t, e, i, r, n = "Global", a = {}) {
        this.__fire(
          this.map,
          "pm:langchange",
          { oldLang: t, activeLang: e, fallback: i, translations: r },
          n,
          a
        );
      },
      _fireGlobalDragModeToggled(t, e = "Global", i = {}) {
        this.__fire(
          this.map,
          "pm:globaldragmodetoggled",
          { enabled: t, map: this.map },
          e,
          i
        );
      },
      _fireGlobalEditModeToggled(t, e = "Global", i = {}) {
        this.__fire(
          this.map,
          "pm:globaleditmodetoggled",
          { enabled: t, map: this.map },
          e,
          i
        );
      },
      _fireGlobalRemovalModeToggled(t, e = "Global", i = {}) {
        this.__fire(
          this.map,
          "pm:globalremovalmodetoggled",
          { enabled: t, map: this.map },
          e,
          i
        );
      },
      _fireGlobalCutModeToggled(t = "Global", e = {}) {
        this.__fire(
          this._map,
          "pm:globalcutmodetoggled",
          { enabled: !!this._enabled, map: this._map },
          t,
          e
        );
      },
      _fireGlobalDrawModeToggled(t = "Global", e = {}) {
        this.__fire(
          this._map,
          "pm:globaldrawmodetoggled",
          { enabled: this._enabled, shape: this._shape, map: this._map },
          t,
          e
        );
      },
      _fireGlobalRotateModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalrotatemodetoggled",
          { enabled: this.globalRotateModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalSplitModeToggled(t = "Global", e = {}) {
        this.__fire(
          this._map,
          "pm:globalsplitmodetoggled",
          { enabled: !!this._enabled, map: this._map },
          t,
          e
        );
      },
      _fireGlobalScaleModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalscalemodetoggled",
          { enabled: this.globalScaleModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalUnionModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalunionmodetoggled",
          { enabled: this.globalUnionModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalDifferenceModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globaldifferencemodetoggled",
          { enabled: this.globalDifferenceModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalBringToFrontModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalbringtofrontmodetoggled",
          { enabled: this.globalBringToFrontModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalSendToBackModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalbringtobackmodetoggled",
          { enabled: this.globalSendToBackModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalCopyLayerModeToggled(t = "Global", e = {}) {
        this.__fire(
          this.map,
          "pm:globalcopylayermodetoggled",
          { enabled: this.globalCopyLayerModeEnabled(), map: this.map },
          t,
          e
        );
      },
      _fireGlobalLineSimplificationModeToggled(t, e = "Global", i = {}) {
        this.__fire(
          this.map,
          "pm:globallinesimplifcationmodetoggled",
          { enabled: t, map: this.map },
          e,
          i
        );
      },
      _fireGlobalLassoModeToggled(t = "Global", e = {}) {
        this.__fire(
          this._map,
          "pm:globallassomodetoggled",
          { enabled: !!this._enabled, map: this._map },
          t,
          e
        );
      },
      _fireSelectionAdd(t, e = "Global", i = {}) {
        this.__fire(this.map, "pm:selectionadd", { layer: t }, e, i);
      },
      _fireSelectionRemove(t, e = "Global", i = {}) {
        this.__fire(this.map, "pm:selectionremove", { layer: t }, e, i);
      },
      _fireContainmentViolation(t = this._layer, e, i = "Edit", r = {}) {
        this.__fire(t, "pm:containmentviolation", { layer: e }, i, r);
      },
      _fireIntersectionViolation(t = this._layer, e, i = "Edit", r = {}) {
        this.__fire(t, "pm:intersectionviolation", { layer: e }, i, r);
      },
      _fireRemoveLayerGroup(t, e = t, i = "Edit", r = {}) {
        this.__fire(t, "pm:remove", { layer: e, shape: void 0 }, i, r);
      },
      _fireKeyeventEvent(t, e, i, r = "Global", n = {}) {
        this.__fire(
          this.map,
          "pm:keyevent",
          { event: t, eventType: e, focusOn: i },
          r,
          n
        );
      },
      __fire(t, e, i, r, n = {}) {
        (i = (0, iu.default)(i, n, { source: r })),
          L.PM.Utils._fireEvent(t, e, i);
      },
    },
    Qe = ru,
    nu = () => ({
      _lastEvents: { keydown: void 0, keyup: void 0, current: void 0 },
      _initKeyListener(t) {
        (this.map = t),
          L.DomEvent.on(document, "keydown keyup", this._onKeyListener, this),
          L.DomEvent.on(window, "blur", this._onBlur, this),
          t.once("unload", this._unbindKeyListenerEvents, this);
      },
      _unbindKeyListenerEvents() {
        L.DomEvent.off(document, "keydown keyup", this._onKeyListener, this),
          L.DomEvent.off(window, "blur", this._onBlur, this);
      },
      _onKeyListener(t) {
        let e = "document";
        this.map.getContainer().contains(t.target) && (e = "map");
        let i = { event: t, eventType: t.type, focusOn: e };
        (this._lastEvents[t.type] = i),
          (this._lastEvents.current = i),
          this.map.pm._fireKeyeventEvent(t, t.type, e);
      },
      _onBlur(t) {
        t.altKey = !1;
        let e = { event: t, eventType: t.type, focusOn: "document" };
        (this._lastEvents[t.type] = e), (this._lastEvents.current = e);
      },
      getLastKeyEvent(t = "current") {
        return this._lastEvents[t];
      },
      isShiftKeyPressed() {
        var t;
        return (t = this._lastEvents.current) == null
          ? void 0
          : t.event.shiftKey;
      },
      isAltKeyPressed() {
        var t;
        return (t = this._lastEvents.current) == null ? void 0 : t.event.altKey;
      },
      isCtrlKeyPressed() {
        var t;
        return (t = this._lastEvents.current) == null
          ? void 0
          : t.event.ctrlKey;
      },
      isMetaKeyPressed() {
        var t;
        return (t = this._lastEvents.current) == null
          ? void 0
          : t.event.metaKey;
      },
      getPressedKey() {
        var t;
        return (t = this._lastEvents.current) == null ? void 0 : t.event.key;
      },
    }),
    au = nu,
    su = Q(Or()),
    ou = {
      _initSelection() {
        this.cleanupSelection(),
          (this._selectionLayerGroup = new L.FeatureGroup()),
          (this._selectionLayerGroup._pmTempLayer = !0),
          this._selectionLayerGroup.addTo(this.map),
          (this._selectedLayers = []),
          (this._selectionFilter = void 0);
      },
      enableSelectionTool(t) {
        (this._filterFnc = t),
          (this._selectionFilter = void 0),
          (this._addedLayersSelection = {}),
          (this._selectionToolEnabled = !0);
        let e = L.PM.Utils.findLayers(this.map);
        for (let i of e)
          this._isRelevantForSelection(i) &&
            i.on("click", this._addClickedLayerToSelection, this);
        this.throttledNewLayersSelection ||
          (this.throttledNewLayersSelection = L.Util.throttle(
            this._addNewLayersToSelection,
            100,
            this
          )),
          this.map.on("layeradd", this._layerAddedSelection, this),
          this.map.on("layeradd", this.throttledNewLayersSelection, this);
      },
      disableSelectionTool() {
        this.cleanupSelection(),
          (this._addedLayersSelection = {}),
          (this._selectionToolEnabled = !1),
          (this._filterFnc = null),
          this.map.off("layeradd", this._layerAddedSelection, this),
          this.map.off("layeradd", this.throttledNewLayersSelection, this);
        let t = L.PM.Utils.findLayers(this.map);
        for (let e of t)
          e.off("click", this._addClickedLayerToSelection, this),
            e.off("remove", this._onSelectedLayerRemove, this);
      },
      selectionToolEnabled() {
        return !!this._selectionToolEnabled;
      },
      _addNewLayersToSelection() {
        let t = this._addedLayersSelection;
        if (((this._addedLayersSelection = {}), this._selectionToolEnabled))
          for (let e in t) {
            let i = t[e];
            this._isRelevantForSelection(i) &&
              i.on("click", this._addClickedLayerToSelection, this);
          }
      },
      _layerAddedSelection({ layer: t }) {
        this._addedLayersSelection[L.stamp(t)] = t;
      },
      _isRelevantForSelection(t) {
        return (
          (this._filterFnc ? this._filterFnc.bind(this) : () => !0)(t) &&
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer
        );
      },
      cleanupSelection() {
        this._selectionLayerGroup &&
          (this._selectionLayerGroup.clearLayers(),
          this._selectedLayers.forEach((t) => {
            t.layer.off("remove", this._onSelectedLayerRemove, this),
              delete t.layer._geomanSelected,
              this._fireSelectionRemove(t.layer);
          }),
          (this._selectedLayers = []));
      },
      _addClickedLayerToSelection(t) {
        let e = t.target;
        e.pm.dragging() ||
          (e._geomanSelected ? this.removeSelection(e) : this.addSelection(e));
      },
      addSelection(t) {
        if (
          t._geomanSelected ||
          (this._selectionFilter && !this._selectionFilter(t))
        )
          return;
        let e,
          i,
          r = {
            weight: 5,
            dashArray: [0, 0],
            ...(0, su.default)(this.globalOptions.selectionLayerStyle),
            interactive: !1,
          };
        if (
          (t instanceof L.Path || t instanceof L.ImageOverlay) &&
          (!(t instanceof L.CircleMarker) || t instanceof L.Circle)
        )
          (e = t.getBounds()), (i = L.rectangle(e, r));
        else {
          let n = r.weight,
            a,
            s,
            o;
          if (t instanceof L.Marker && t.options.textMarker) {
            let x = t.pm.getElement().getBoundingClientRect();
            (a = [x.width, x.height]),
              (s = t.options.icon.options.iconAnchor || [0, 0]);
          } else if (t instanceof L.Marker)
            (a = t.options.icon.options.iconSize),
              (s = t.options.icon.options.iconAnchor || [0, 0]);
          else if (t instanceof L.CircleMarker)
            (a = [t.getRadius() * 2, t.getRadius() * 2]),
              (s = [t.getRadius(), t.getRadius()]);
          else return;
          let l = [a[0], a[1]],
            u = [a[0], a[1]];
          if (
            ((u[0] += n),
            (u[1] += n),
            (l[0] += n * 2),
            (l[1] += n * 2),
            t instanceof L.Marker && t.options.textMarker)
          )
            o = [10, 10];
          else if (t instanceof L.Marker) o = [l[0] / 2, s[1] + n];
          else if (t instanceof L.CircleMarker) o = [l[0] / 2, s[1] + n];
          else return;
          let p = L.SVG.create("svg");
          p.setAttribute("width", l[0]), p.setAttribute("height", l[1]);
          let c = L.SVG.create("rect");
          c.setAttribute("width", u[0]),
            c.setAttribute("height", u[1]),
            c.setAttribute("x", n / 2),
            c.setAttribute("y", n / 2);
          let b = { _path: c, options: {} };
          L.Util.setOptions(b, L.Rectangle.prototype.options),
            L.Util.setOptions(b, r),
            L.SVG.prototype._updateStyle.call(this, b),
            p.appendChild(b._path),
            (i = L.marker(t.getLatLng(), {
              ...r,
              icon: L.divIcon({
                className: "",
                iconAnchor: o,
                iconSize: l,
                html: p,
              }),
            }));
        }
        (i._pmTempLayer = !0),
          i.addTo(this._selectionLayerGroup),
          this._selectedLayers.push({ layer: t, selectionLayer: i }),
          (t._geomanSelected = !0),
          t.on("remove", this._onSelectedLayerRemove, this),
          t.on("pm:change pm:edit move", this._updateSelectionOfLayer, this),
          this._fireSelectionAdd(t);
      },
      removeSelection(t) {
        if (t._geomanSelected) {
          let e = this._selectedLayers.findIndex((i) => i.layer === t);
          e > -1 &&
            (this._selectedLayers[e].selectionLayer.removeFrom(
              this._selectionLayerGroup
            ),
            this._selectedLayers.splice(e, 1),
            t.off("remove", this._onSelectedLayerRemove, this),
            t.off("remove", this._onSelectedLayerRemove, this),
            this._fireSelectionRemove(t)),
            (t._geomanSelected = !1);
        }
      },
      isLayerSelected(t) {
        return !!t._geomanSelected;
      },
      getSelectedLayers() {
        return this._selectedLayers.map((t) => t.layer);
      },
      _onSelectedLayerRemove(t) {
        let e = t.target;
        this.removeSelection(e);
      },
      _updateSelectionOfLayer(t) {
        let e = t.target,
          i = this._selectedLayers.find((r) => r.layer === e);
        i &&
          (i.selectionLayer instanceof L.Path
            ? (i.selectionLayer.setBounds(e.getBounds()),
              i.selectionLayer.bringToFront())
            : i.selectionLayer instanceof L.Marker &&
              i.selectionLayer.setLatLng(e.getLatLng()));
      },
    },
    lu = ou,
    uu = L.Class.extend({
      includes: [fo, Lo, Co, vo, Qe, Eo, lu, Vl, ql, Jl, Zl, Xl, Ql, eu],
      initialize(t) {
        (this.map = t),
          (this.Draw = new L.PM.Draw(t)),
          (this.Toolbar = new L.PM.Toolbar(t)),
          (this.Keyboard = au()),
          (this.globalOptions = {
            pinning: !1,
            snappable: !0,
            layerGroup: void 0,
            snappingOrder: [
              "Marker",
              "CircleMarker",
              "Circle",
              "Line",
              "Polygon",
              "Rectangle",
            ],
            panes: {
              vertexPane: "markerPane",
              layerPane: "overlayPane",
              markerPane: "markerPane",
            },
            draggable: !0,
            measurements: {
              measurement: !1,
              showTooltip: !0,
              showTooltipOnHover: !0,
              totalLength: !0,
              segmentLength: !0,
              area: !0,
              radius: !0,
              perimeter: !0,
              height: !0,
              width: !0,
              coordinates: !0,
              displayFormat: "metric",
            },
            autoTracing: !1,
            selectionLayerStyle: { fill: !1, color: "red", dashArray: [5, 10] },
          }),
          this.Keyboard._initKeyListener(t),
          this.map.on("zoomend", this._syncLayers, this),
          this._initSelection();
      },
      setLang(t = "en", e, i = "en") {
        let r = L.PM.activeLang;
        e && (ce[t] = (0, Rr.default)(ce[i], e)),
          (L.PM.activeLang = t),
          this.map.pm.Toolbar.reinit(),
          this._fireLangChange(r, t, i, ce[t]);
      },
      addControls(t) {
        this.Toolbar.addControls(t);
      },
      removeControls() {
        this.Toolbar.removeControls();
      },
      toggleControls() {
        this.Toolbar.toggleControls();
      },
      controlsVisible() {
        return this.Toolbar.isVisible;
      },
      enableDraw(t = "Polygon", e) {
        t === "Poly" && (t = "Polygon"), this.Draw.enable(t, e);
      },
      disableDraw(t = "Polygon") {
        t === "Poly" && (t = "Polygon"), this.Draw.disable(t);
      },
      setPathOptions(t, e = {}) {
        let i = e.ignoreShapes || [],
          r = e.merge || !1;
        this.map.pm.Draw.shapes.forEach((n) => {
          i.indexOf(n) === -1 && this.map.pm.Draw[n].setPathOptions(t, r);
        });
      },
      getGlobalOptions() {
        return this.globalOptions;
      },
      setGlobalOptions(t) {
        var a, s, o;
        t != null &&
          t.snapGuidesAngles &&
          (this.globalOptions.snapGuidesAngles = t.snapGuidesAngles),
          t != null &&
            t.requireContainment &&
            (this.globalOptions.requireContainment = t.requireContainment),
          t != null &&
            t.preventIntersection &&
            (this.globalOptions.preventIntersection = t.preventIntersection);
        let e = (0, Rr.default)(this.globalOptions, t);
        e.editable &&
          ((e.resizeableCircleMarker = e.editable), delete e.editable);
        let i = !1;
        this.map.pm.Draw.CircleMarker.enabled() &&
          !!this.map.pm.Draw.CircleMarker.options.resizeableCircleMarker !=
            !!e.resizeableCircleMarker &&
          (this.map.pm.Draw.CircleMarker.disable(), (i = !0));
        let r = !1;
        this.map.pm.Draw.Circle.enabled() &&
          !!this.map.pm.Draw.Circle.options.resizableCircle !=
            !!e.resizableCircle &&
          (this.map.pm.Draw.Circle.disable(), (r = !0)),
          this.map.pm.Draw.shapes.forEach((l) => {
            this.map.pm.Draw[l].setOptions(e);
          }),
          i && this.map.pm.Draw.CircleMarker.enable(),
          r && this.map.pm.Draw.Circle.enable();
        let n = this.map.pm.Draw.getActiveShape();
        n &&
          ((s = (a = this.map.pm.Draw[n])._addSnapGuidesWhileDrawing) == null ||
            s.call(a)),
          L.PM.Utils.findLayers(this.map).forEach((l) => {
            l.pm.setOptions(e);
          }),
          this.Toolbar.toggleButton("pinningOption", e.pinning, !1),
          this.Toolbar.toggleButton("snappingOption", e.snappable, !1),
          this.Toolbar.toggleButton("autoTracingOption", e.autoTracing, !1),
          this.map.fire("pm:globaloptionschanged"),
          (this.globalOptions = e),
          this.applyGlobalOptions(),
          (o = this.globalOptions.measurements) != null && o.measurement
            ? this.map.on("layeradd", this._applyMeasurementToNewLayer, this)
            : this.map.off("layeradd", this._applyMeasurementToNewLayer, this);
      },
      applyGlobalOptions() {
        L.PM.Utils.findLayers(this.map).forEach((t) => {
          t.pm.enabled() && t.pm.applyOptions();
        }),
          this.globalOptions.limitMarkersCountGlobally &&
            this.handleGlobalMarkerLimitation();
      },
      handleGlobalMarkerLimitation() {
        this.vertexMarkers = [];
      },
      _areMarkersClosestGlobally(t, e) {
        let i = this.globalOptions.limitMarkersToCount || -1,
          r = this.vertexMarkers;
        r.push(...t);
        let n = r.filter((s, o, l) => l.indexOf(s) === o);
        n.sort((s, o) => {
          let l = s._latlng.distanceTo(e),
            u = o._latlng.distanceTo(e);
          return l - u;
        });
        let a = n.filter((s, o) => (i > -1 ? o < i : !0));
        return (
          n.filter((s) => !a.includes(s)).map((s) => this.map.removeLayer(s)),
          (this.vertexMarkers = a),
          t.filter((s) => a.includes(s))
        );
      },
      globalDrawModeEnabled() {
        return !!this.Draw.getActiveShape();
      },
      globalCutModeEnabled() {
        return !!this.Draw.Cut.enabled();
      },
      enableGlobalCutMode(t) {
        return this.Draw.Cut.enable(t);
      },
      toggleGlobalCutMode(t) {
        return this.Draw.Cut.toggle(t);
      },
      disableGlobalCutMode() {
        return this.Draw.Cut.disable();
      },
      getGeomanLayers(t = !1) {
        let e = L.PM.Utils.findLayers(this.map);
        if (!t) return e;
        let i = L.featureGroup();
        return (
          (i._pmTempLayer = !0),
          e.forEach((r) => {
            i.addLayer(r);
          }),
          i
        );
      },
      getGeomanDrawLayers(t = !1) {
        let e = L.PM.Utils.findLayers(this.map).filter(
          (r) => r._drawnByGeoman === !0
        );
        if (!t) return e;
        let i = L.featureGroup();
        return (
          (i._pmTempLayer = !0),
          e.forEach((r) => {
            i.addLayer(r);
          }),
          i
        );
      },
      _getContainingLayer() {
        return this.globalOptions.layerGroup &&
          this.globalOptions.layerGroup instanceof L.LayerGroup
          ? this.globalOptions.layerGroup
          : this.map;
      },
      _isCRSSimple() {
        return this.map.options.crs === L.CRS.Simple;
      },
      _touchEventCounter: 0,
      _addTouchEvents(t) {
        this._touchEventCounter === 0 &&
          (L.DomEvent.on(t, "touchmove", this._canvasTouchMove, this),
          L.DomEvent.on(
            t,
            "touchstart touchend touchcancel",
            this._canvasTouchClick,
            this
          )),
          (this._touchEventCounter += 1);
      },
      _removeTouchEvents(t) {
        this._touchEventCounter === 1 &&
          (L.DomEvent.off(t, "touchmove", this._canvasTouchMove, this),
          L.DomEvent.off(
            t,
            "touchstart touchend touchcancel",
            this._canvasTouchClick,
            this
          )),
          (this._touchEventCounter =
            this._touchEventCounter <= 1 ? 0 : this._touchEventCounter - 1);
      },
      _canvasTouchMove(t) {
        ee(this.map)._onMouseMove(this._createMouseEvent("mousemove", t));
      },
      _canvasTouchClick(t) {
        let e = "";
        t.type === "touchstart" || t.type === "pointerdown"
          ? (e = "mousedown")
          : (t.type === "touchend" ||
              t.type === "pointerup" ||
              t.type === "touchcancel" ||
              t.type === "pointercancel") &&
            (e = "mouseup"),
          e && ee(this.map)._onClick(this._createMouseEvent(e, t));
      },
      _createMouseEvent(t, e) {
        let i,
          r = e.touches[0] || e.changedTouches[0];
        try {
          i = new MouseEvent(t, {
            bubbles: e.bubbles,
            cancelable: e.cancelable,
            view: e.view,
            detail: r.detail,
            screenX: r.screenX,
            screenY: r.screenY,
            clientX: r.clientX,
            clientY: r.clientY,
            ctrlKey: e.ctrlKey,
            altKey: e.altKey,
            shiftKey: e.shiftKey,
            metaKey: e.metaKey,
            button: e.button,
            relatedTarget: e.relatedTarget,
          });
        } catch {
          (i = document.createEvent("MouseEvents")),
            i.initMouseEvent(
              t,
              e.bubbles,
              e.cancelable,
              e.view,
              r.detail,
              r.screenX,
              r.screenY,
              r.clientX,
              r.clientY,
              e.ctrlKey,
              e.altKey,
              e.shiftKey,
              e.metaKey,
              e.button,
              e.relatedTarget
            );
        }
        return i;
      },
      enableGlobalSplitMode(t) {
        return this.Draw.Split.enable(t);
      },
      toggleGlobalSplitMode(t) {
        return this.Draw.Split.toggle(t);
      },
      disableGlobalSplitMode() {
        return this.Draw.Split.disable();
      },
      enableGlobalLassoMode(t) {
        return this.Draw.Lasso.enable(t);
      },
      toggleGlobalLassoMode(t) {
        return this.Draw.Lasso.toggle(t);
      },
      disableGlobalLassoMode() {
        return this.Draw.Lasso.disable();
      },
      _syncLayers() {
        L.PM.Utils.findLayers(this.map)
          .filter(
            (t) => t instanceof L.CircleMarker && !(t instanceof L.Circle)
          )
          .forEach((t) => {
            t.pm.addMeasurementTooltipToLayer(t);
          });
      },
      _applyMeasurementToNewLayer(t) {
        let { layer: e } = t;
        e.pm &&
          !(e instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !e.options.pmIgnore) ||
            (L.PM.optIn && e.options.pmIgnore === !1)) &&
          !e._pmTempLayer &&
          e.pm.initMeasurement &&
          (e.pm.setOptions({ measurements: this.globalOptions.measurements }),
          e.pm.initMeasurement(),
          e.pm.addMeasurementTooltipToLayer(e),
          e.closeTooltip());
      },
      setLassoAppendMode() {
        this.map.pm.Draw.Lasso.setAppendMode();
      },
      setLassoSubtractMode() {
        this.map.pm.Draw.Lasso.setSubtractMode();
      },
      setLassoResetMode() {
        this.map.pm.Draw.Lasso.setResetMode();
      },
      getLassoMode() {
        return this.map.pm.Draw.Lasso.getMode();
      },
      setLassoIntersectSelectMode() {
        this.map.pm.Draw.Lasso.setIntersectSelectMode();
      },
      setLassoContainSelectMode() {
        this.map.pm.Draw.Lasso.setContainSelectMode();
      },
      getLassoSelectMode() {
        return this.map.pm.Draw.Lasso.getSelectMode();
      },
    }),
    hu = uu,
    pu = L.Control.extend({
      includes: [Qe],
      options: { position: "topleft", disableByOtherButtons: !0 },
      initialize(t) {
        this._button = L.Util.extend({}, this.options, t);
      },
      onAdd(t) {
        return (
          (this._map = t),
          this._map.pm.Toolbar.options.oneBlock
            ? (this._container = this._map.pm.Toolbar._createContainer(
                this.options.position
              ))
            : this._button.tool === "edit"
            ? (this._container = this._map.pm.Toolbar.editContainer)
            : this._button.tool === "options"
            ? (this._container = this._map.pm.Toolbar.optionsContainer)
            : this._button.tool === "custom"
            ? (this._container = this._map.pm.Toolbar.customContainer)
            : (this._container = this._map.pm.Toolbar.drawContainer),
          this._renderButton(),
          this._container
        );
      },
      _renderButton() {
        let t = this.buttonsDomNode;
        (this.buttonsDomNode = this._makeButton(this._button)),
          t
            ? t.replaceWith(this.buttonsDomNode)
            : this._container.appendChild(this.buttonsDomNode);
      },
      onRemove() {
        return this.buttonsDomNode.remove(), this._container;
      },
      getText() {
        return this._button.text;
      },
      getIconUrl() {
        return this._button.iconUrl;
      },
      destroy() {
        (this._button = {}), this._update();
      },
      toggle(t) {
        return (
          typeof t == "boolean"
            ? (this._button.toggleStatus = t)
            : (this._button.toggleStatus = !this._button.toggleStatus),
          this._applyStyleClasses(),
          this._updateActiveAction(this._button),
          this._button.toggleStatus
        );
      },
      toggled() {
        return this._button.toggleStatus;
      },
      onCreate() {
        this.toggle(!1);
      },
      disable() {
        this.toggle(!1), (this._button.disabled = !0), this._updateDisabled();
      },
      enable() {
        (this._button.disabled = !1),
          this._updateDisabled(),
          this._updateActiveAction(this._button);
      },
      _triggerClick(t) {
        t && t.preventDefault(),
          !this._button.disabled &&
            (this._button.onClick(t, { button: this, event: t }),
            this._clicked(t),
            this._button.afterClick(t, { button: this, event: t }));
      },
      _makeButton(t) {
        let e = this.options.position.indexOf("right") > -1 ? "pos-right" : "",
          i = L.DomUtil.create(
            "div",
            `button-container  ${e}`,
            this._container
          );
        t.title && i.setAttribute("title", t.title);
        let r = L.DomUtil.create("a", "leaflet-buttons-control-button", i);
        r.setAttribute("role", "button"),
          r.setAttribute("tabindex", "0"),
          (r.href = "#");
        let n = L.DomUtil.create("div", `leaflet-pm-actions-container ${e}`, i),
          a = t.actions,
          s = {
            cancel: {
              text: N("actions.cancel"),
              title: N("actions.cancel"),
              onClick() {
                this._triggerClick();
              },
            },
            finishMode: {
              text: N("actions.finish"),
              title: N("actions.finish"),
              onClick() {
                this._triggerClick();
              },
            },
            removeLastVertex: {
              text: N("actions.removeLastVertex"),
              title: N("actions.removeLastVertex"),
              onClick() {
                this._map.pm.Draw[t.jsClass]._removeLastVertex();
              },
            },
            finish: {
              text: N("actions.finish"),
              title: N("actions.finish"),
              onClick(l) {
                this._map.pm.Draw[t.jsClass]._finishShape(l);
              },
            },
          };
        (t._preparedActions = a.map((l) => {
          var b;
          let u = typeof l == "string" ? l : l.name,
            p;
          if (s[u]) p = s[u];
          else if (this._map.pm.Toolbar._getMasterButtonForButtonName(u)) {
            let x =
              (b =
                this._map.pm.Toolbar._getMasterButtonForButtonName(u).buttons[
                  u
                ]) == null
                ? void 0
                : b._button;
            if (x && this._map.pm.Toolbar.options[u])
              (this._modeAsAction = !0),
                (p = {
                  name: u,
                  title: x.title,
                  text: `<div class='pm-action-button-mode ${x.className}' title='${x.title}' />`,
                  onClick: () => this._switchMultiControl(u, !0),
                });
            else return;
          } else if (l.text) p = l;
          else return;
          let c = L.DomUtil.create(
            "a",
            `leaflet-pm-action ${e} action-${u}`,
            n
          );
          if (
            (c.setAttribute("role", "button"),
            c.setAttribute("tabindex", "0"),
            (c.href = "#"),
            p.title && (c.title = p.title),
            (c.innerHTML = p.text),
            L.DomEvent.disableClickPropagation(c),
            L.DomEvent.on(c, "click", L.DomEvent.stop),
            (p._node = c),
            !t.disabled && p.onClick)
          ) {
            let x = (w) => {
              w.preventDefault();
              let F = "",
                { buttons: O } = this._map.pm.Toolbar;
              for (let I in O)
                if (O[I]._button === t) {
                  F = I;
                  break;
                }
              this._fireActionClick(p, F, t);
            };
            L.DomEvent.addListener(c, "click", x, this),
              L.DomEvent.addListener(c, "click", p.onClick, this),
              L.DomEvent.addListener(c, "click", () =>
                this._updateActiveAction(t)
              );
          }
          return p;
        })),
          this._updateActiveAction(t),
          t.toggleStatus && L.DomUtil.addClass(i, "active");
        let o = L.DomUtil.create("div", "control-icon", r);
        return (
          t.iconUrl && o.setAttribute("src", t.iconUrl),
          t.className && L.DomUtil.addClass(o, t.className),
          L.DomEvent.disableClickPropagation(r),
          L.DomEvent.on(r, "click", L.DomEvent.stop),
          t.disabled ||
            (L.DomEvent.addListener(r, "click", this._onBtnClick, this),
            L.DomEvent.addListener(r, "click", this._triggerClick, this)),
          t.disabled &&
            (L.DomUtil.addClass(r, "pm-disabled"),
            r.setAttribute("aria-disabled", "true")),
          i
        );
      },
      _applyStyleClasses() {
        this._container &&
          (!this._button.toggleStatus || this._button.cssToggle === !1
            ? (L.DomUtil.removeClass(this.buttonsDomNode, "active"),
              L.DomUtil.removeClass(this._container, "activeChild"))
            : (L.DomUtil.addClass(this.buttonsDomNode, "active"),
              L.DomUtil.addClass(this._container, "activeChild")));
      },
      _onBtnClick() {
        if (this._button.disabled) return;
        this._button.disableOtherButtons &&
          this._map.pm.Toolbar.triggerClickOnToggledButtons(this);
        let t = "",
          { buttons: e } = this._map.pm.Toolbar;
        for (let i in e)
          if (e[i]._button === this._button) {
            t = i;
            break;
          }
        this._fireButtonClick(t, this._button);
      },
      _clicked() {
        this._button.doToggle && this.toggle();
      },
      _updateDisabled() {
        if (!this._container) return;
        let t = "pm-disabled",
          e = this.buttonsDomNode.children[0];
        this._button.disabled
          ? (L.DomUtil.addClass(e, t), e.setAttribute("aria-disabled", "true"))
          : (L.DomUtil.removeClass(e, t),
            e.setAttribute("aria-disabled", "false"));
      },
      _switchMultiControl(t, e = !1) {
        if (!this._map) return;
        let i = this._map.pm.Toolbar._getMasterButtonForButtonName(t),
          r = new CustomEvent("switch-toolbar-button");
        e && i.activeButton._triggerClick(r),
          (i.activeButton._button = i.buttons[t]._button),
          (i.activeButton._activeMode = t),
          i.activeButton._renderButton(),
          e && i.activeButton._triggerClick(r);
      },
      _updateActiveAction(t) {
        var e;
        (e = t._preparedActions) == null ||
          e.forEach((i) => {
            i != null &&
              i._node &&
              (i.isActive && i.isActive.call(this)
                ? L.DomUtil.addClass(i._node, "active-action")
                : L.DomUtil.removeClass(i._node, "active-action"));
          });
      },
    }),
    cu = pu;
  L.Control.PMButton = cu;
  var du = L.Class.extend({
      options: {
        drawMarker: !0,
        drawRectangle: !0,
        drawPolyline: !0,
        drawPolygon: !0,
        drawCircle: !0,
        drawCircleMarker: !0,
        drawText: !0,
        editMode: !0,
        dragMode: !0,
        cutPolygon: !0,
        splitMode: !0,
        removalMode: !0,
        rotateMode: !0,
        scaleMode: !0,
        pinningOption: !0,
        snappingOption: !0,
        drawControls: !0,
        editControls: !0,
        optionsControls: !0,
        customControls: !0,
        oneBlock: !1,
        position: "topleft",
        positions: { draw: "", edit: "", options: "", custom: "" },
        autoTracingOption: !0,
        snapGuidesOption: !0,
        spitalMode: !0,
        unionMode: !0,
        differenceMode: !0,
        bringToMode: !1,
        sendToBackMode: !0,
        bringToFrontMode: !0,
        copyLayerMode: !1,
        lineSimplificationMode: !1,
        lassoMode: !1,
        drawFreehand: !1,
        drawCustomShape: !1,
      },
      customButtons: [],
      _masterButtonReference: {},
      _multiButtons: {},
      initialize(t) {
        (this.customButtons = []),
          (this._masterButtonReference = {}),
          (this._multiButtons = {}),
          (this.options.positions = {
            draw: "",
            edit: "",
            options: "",
            custom: "",
          }),
          this.init(t);
      },
      reinit() {
        let t = this.isVisible;
        this.removeControls(), this._defineButtons(), t && this.addControls();
      },
      init(t) {
        (this.map = t),
          (this.buttons = {}),
          (this.isVisible = !1),
          (this.drawContainer = L.DomUtil.create(
            "div",
            "leaflet-pm-toolbar leaflet-pm-draw leaflet-bar leaflet-control"
          )),
          (this.editContainer = L.DomUtil.create(
            "div",
            "leaflet-pm-toolbar leaflet-pm-edit leaflet-bar leaflet-control"
          )),
          (this.optionsContainer = L.DomUtil.create(
            "div",
            "leaflet-pm-toolbar leaflet-pm-options leaflet-bar leaflet-control"
          )),
          (this.customContainer = L.DomUtil.create(
            "div",
            "leaflet-pm-toolbar leaflet-pm-custom leaflet-bar leaflet-control"
          )),
          this._defineButtons();
      },
      _createContainer(t) {
        let e = `${t}Container`;
        return (
          this[e] ||
            (this[e] = L.DomUtil.create(
              "div",
              `leaflet-pm-toolbar leaflet-pm-${t} leaflet-bar leaflet-control`
            )),
          this[e]
        );
      },
      getButtons() {
        return this.buttons;
      },
      addControls(t = this.options) {
        typeof t.editPolygon < "u" && (t.editMode = t.editPolygon),
          typeof t.deleteLayer < "u" && (t.removalMode = t.deleteLayer),
          L.Util.setOptions(this, t),
          this.applyIconStyle(),
          (this.isVisible = !0),
          this._showHideButtons();
      },
      applyIconStyle() {
        let t = this.getButtons(),
          e = {
            geomanIcons: {
              drawMarker: "control-icon leaflet-pm-icon-marker",
              drawPolyline: "control-icon leaflet-pm-icon-polyline",
              drawRectangle: "control-icon leaflet-pm-icon-rectangle",
              drawPolygon: "control-icon leaflet-pm-icon-polygon",
              drawCircle: "control-icon leaflet-pm-icon-circle",
              drawCircleMarker: "control-icon leaflet-pm-icon-circle-marker",
              editMode: "control-icon leaflet-pm-icon-edit",
              dragMode: "control-icon leaflet-pm-icon-drag",
              cutPolygon: "control-icon leaflet-pm-icon-cut",
              splitMode: "control-icon leaflet-pm-icon-split",
              removalMode: "control-icon leaflet-pm-icon-delete",
              drawText: "control-icon leaflet-pm-icon-text",
            },
          };
        for (let i in t) {
          let r = t[i];
          L.Util.setOptions(r, { className: e.geomanIcons[i] });
        }
      },
      removeControls() {
        let t = this.getButtons();
        for (let e in t) t[e].remove();
        this.isVisible = !1;
      },
      toggleControls(t = this.options) {
        this.isVisible ? this.removeControls() : this.addControls(t);
      },
      _addButton(t, e) {
        return (
          (this.buttons[t] = e),
          (this.options[t] = !!this.options[t] || !1),
          this.buttons[t]
        );
      },
      _addMultiButton(t, e) {
        var s;
        let i = this.options[t],
          r = {},
          n,
          a;
        i && e[i] && ((a = new L.Control.PMButton(e[i])), (r[t] = a), (n = i));
        for (let o in e)
          (this._masterButtonReference[o] = t),
            (s = this.buttons[o]) == null || s.remove(),
            (r[o] = new L.Control.PMButton(e[o])),
            !a &&
              this.options[o] &&
              ((a = new L.Control.PMButton(e[o])), (r[t] = a), (n = o));
        (this.buttons[t] = a || new L.Control.PMButton(Object.values(e)[0])),
          (this.buttons[t]._activeMode = n),
          (this.options[t] = (!!this.options[t] && a) || !1),
          (this._multiButtons[t] = r);
      },
      _getMasterButtonForButtonName(t) {
        let e = this._masterButtonReference[t];
        return e
          ? {
              defaultButtonName: e,
              buttons: this._multiButtons[e],
              activeButton: this.buttons[e],
            }
          : null;
      },
      triggerClickOnToggledButtons(t) {
        for (let e in this.buttons) {
          let i = this.buttons[e];
          i._button.disableByOtherButtons &&
            i !== t &&
            i.toggled() &&
            i._triggerClick();
        }
      },
      toggleButton(t, e, i = !0) {
        t === "editPolygon" && (t = "editMode"),
          t === "deleteLayer" && (t = "removalMode");
        let r = this._getMasterButtonForButtonName(t),
          n = (r == null ? void 0 : r.defaultButtonName) || t;
        return (
          r && r.activeButton._switchMultiControl(t),
          i && this.triggerClickOnToggledButtons(this.buttons[n]),
          this.buttons[n] ? this.buttons[n].toggle(e) : !1
        );
      },
      _defineButtons() {
        let t = {
            className: "control-icon leaflet-pm-icon-marker",
            title: N("buttonTitles.drawMarkerButton"),
            jsClass: "Marker",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["cancel"],
          },
          e = {
            title: N("buttonTitles.drawPolyButton"),
            className: "control-icon leaflet-pm-icon-polygon",
            jsClass: "Polygon",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["finish", "removeLastVertex", "cancel"],
          },
          i = {
            className: "control-icon leaflet-pm-icon-polyline",
            title: N("buttonTitles.drawLineButton"),
            jsClass: "Line",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["finish", "removeLastVertex", "cancel"],
          },
          r = {
            title: N("buttonTitles.drawCircleButton"),
            className: "control-icon leaflet-pm-icon-circle",
            jsClass: "Circle",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["cancel"],
          },
          n = {
            title: N("buttonTitles.drawCircleMarkerButton"),
            className: "control-icon leaflet-pm-icon-circle-marker",
            jsClass: "CircleMarker",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["cancel"],
          },
          a = {
            title: N("buttonTitles.drawRectButton"),
            className: "control-icon leaflet-pm-icon-rectangle",
            jsClass: "Rectangle",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["cancel"],
          },
          s = {
            title: N("buttonTitles.editButton"),
            className: "control-icon leaflet-pm-icon-edit",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalEditMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          o = {
            title: N("buttonTitles.dragButton"),
            className: "control-icon leaflet-pm-icon-drag",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalDragMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          l = {
            title: N("buttonTitles.cutButton"),
            className: "control-icon leaflet-pm-icon-cut",
            jsClass: "Cut",
            onClick: () => {},
            afterClick: (g, _) => {
              var y, v;
              (v = (y = this.map.pm) == null ? void 0 : y.getGlobalOptions()) !=
                null && v.cutAsCircle
                ? (_.button._button.jsClass = "CutCircle")
                : (_.button._button.jsClass = "Cut"),
                this.map.pm.Draw[_.button._button.jsClass].toggle({
                  snappable: !0,
                  cursorMarker: !0,
                  allowSelfIntersection: !1,
                });
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finish", "removeLastVertex", "cancel"],
          },
          u = {
            title: N("buttonTitles.deleteButton"),
            className: "control-icon leaflet-pm-icon-delete",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalRemovalMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          p = {
            title: N("buttonTitles.rotateButton"),
            className: "control-icon leaflet-pm-icon-rotate",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalRotateMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          c = {
            className: "control-icon leaflet-pm-icon-text",
            title: N("buttonTitles.drawTextButton"),
            jsClass: "Text",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: ["cancel"],
          },
          b = {
            title: N("buttonTitles.customShapeButton"),
            className: "control-icon leaflet-pm-icon-custom-shape",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.customShapeDrawEnabled() &&
                this.map.pm.disableCustomShapeDraw();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "draw",
            actions: ["finishMode"],
          };
        this._addButton("drawMarker", new L.Control.PMButton(t)),
          this._addButton("drawPolyline", new L.Control.PMButton(i)),
          this._addButton("drawRectangle", new L.Control.PMButton(a)),
          this._addButton("drawPolygon", new L.Control.PMButton(e)),
          this._addButton("drawCircle", new L.Control.PMButton(r)),
          this._addButton("drawCircleMarker", new L.Control.PMButton(n)),
          this._addButton("drawText", new L.Control.PMButton(c)),
          this._addButton("drawCustomShape", new L.Control.PMButton(b)),
          this._addButton("editMode", new L.Control.PMButton(s)),
          this._addButton("dragMode", new L.Control.PMButton(o)),
          this._addButton("cutPolygon", new L.Control.PMButton(l)),
          this._addButton("removalMode", new L.Control.PMButton(u)),
          this._addButton("rotateMode", new L.Control.PMButton(p));
        let x = {
            title: N("buttonTitles.pinningButton"),
            className: "control-icon leaflet-pm-icon-pinning",
            onClick: () => {},
            afterClick: () => {
              let { pinning: g } = this.map.pm.getGlobalOptions();
              this.map.pm.setGlobalOptions({ pinning: !g });
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !1,
            disableByOtherButtons: !1,
            position: this.options.position,
            tool: "options",
            actions: [],
          },
          w = {
            title: N("buttonTitles.snappingButton"),
            className: "control-icon leaflet-pm-icon-snapping",
            onClick: () => {},
            afterClick: () => {
              let { snappable: g } = this.map.pm.getGlobalOptions();
              this.map.pm.setGlobalOptions({ snappable: !g });
            },
            doToggle: !0,
            toggleStatus: !0,
            disableOtherButtons: !1,
            disableByOtherButtons: !1,
            position: this.options.position,
            tool: "options",
            actions: [],
          },
          F = {
            name: "splitMode",
            title: N("buttonTitles.splitButton"),
            className: "control-icon leaflet-pm-icon-split",
            jsClass: "Split",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle({
                snappable: !0,
                cursorMarker: !0,
                allowSelfIntersection: !1,
              });
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finish", "removeLastVertex", "cancel"],
          },
          O = {
            title: N("buttonTitles.scaleButton"),
            className: "control-icon leaflet-pm-icon-scale",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalScaleMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          I = {
            title: N("buttonTitles.autoTracingButton"),
            className: "control-icon leaflet-pm-icon-autotracing",
            onClick: () => {},
            afterClick: () => {
              let { autoTracing: g } = this.map.pm.getGlobalOptions();
              this.map.pm.setGlobalOptions({ autoTracing: !g });
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !1,
            disableByOtherButtons: !1,
            position: this.options.position,
            tool: "options",
            actions: [],
          },
          f = {
            title: N("buttonTitles.snapGuidesButton"),
            className: "control-icon leaflet-pm-icon-snapguides",
            onClick: () => {},
            afterClick: () => {
              let { showSnapGuides: g } = this.map.pm.getGlobalOptions();
              this.map.pm.setGlobalOptions({ showSnapGuides: !g });
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !1,
            disableByOtherButtons: !1,
            position: this.options.position,
            tool: "options",
            actions: [],
          },
          C = {
            title: N("buttonTitles.unionButton"),
            className: "control-icon leaflet-pm-icon-union",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalUnionMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["differenceMode", "cancel"],
          },
          M = {
            title: N("buttonTitles.differenceButton"),
            className: "control-icon leaflet-pm-icon-difference",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalDifferenceMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["unionMode", "cancel"],
          },
          T = {
            title: N("buttonTitles.sendToBackButton"),
            className: "control-icon leaflet-pm-icon-send-to-back",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalSendToBackMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["bringToFrontMode", "cancel"],
          },
          k = {
            title: N("buttonTitles.bringToFrontButton"),
            className: "control-icon leaflet-pm-icon-bring-to-front",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalBringToFrontMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["sendToBackMode", "cancel"],
          },
          S = {
            title: N("buttonTitles.copyLayerButton"),
            className: "control-icon leaflet-pm-icon-copy-layer",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalCopyLayerMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: [
              "finishMode",
              {
                name: "reset",
                text: N("actions.reset"),
                title: N("actions.reset"),
                onClick: () => {
                  this.map.pm.resetCopyLayerMode();
                },
              },
            ],
          },
          h = {
            title: N("buttonTitles.lineSimplificationButton"),
            className: "control-icon leaflet-pm-icon-line-simplification",
            onClick: () => {},
            afterClick: () => {
              this.map.pm.toggleGlobalLineSimplificationMode();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: ["finishMode"],
          },
          d = {
            title: N("buttonTitles.freeHandButton"),
            className: "control-icon leaflet-pm-icon-freehand",
            jsClass: "Freehand",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            actions: [
              {
                text: "Line",
                name: "freehand-line",
                onClick: function () {
                  (this._map.pm.Draw[
                    this._button.jsClass
                  ].options.freehandOptions.fill = !1),
                    this._map.pm.Draw[this._button.jsClass].enable();
                },
                isActive: function () {
                  return !this._map.pm.Draw[this._button.jsClass].options
                    .freehandOptions.fill;
                },
              },
              {
                text: "Polygon",
                name: "freehand-polygon",
                onClick: function () {
                  (this._map.pm.Draw[
                    this._button.jsClass
                  ].options.freehandOptions.fill = !0),
                    this._map.pm.Draw[this._button.jsClass].enable();
                },
                isActive: function () {
                  return !!this._map.pm.Draw[this._button.jsClass].options
                    .freehandOptions.fill;
                },
              },
              "cancel",
            ],
          },
          m = {
            title: N("buttonTitles.lassoButton"),
            className: "control-icon leaflet-pm-icon-lasso",
            jsClass: "Lasso",
            onClick: () => {},
            afterClick: (g, _) => {
              this.map.pm.Draw[_.button._button.jsClass].toggle();
            },
            doToggle: !0,
            toggleStatus: !1,
            disableOtherButtons: !0,
            position: this.options.position,
            tool: "edit",
            actions: [
              {
                text: N("actions.clear"),
                name: "lasso-clear",
                onClick: function () {
                  this._map.pm.Draw[this._button.jsClass].clearSelection();
                },
              },
              "finishMode",
            ],
          };
        this._addButton("drawFreehand", new L.Control.PMButton(d)),
          this._addButton("lassoMode", new L.Control.PMButton(m)),
          this._addButton("splitMode", new L.Control.PMButton(F)),
          this._addButton("scaleMode", new L.Control.PMButton(O)),
          this._addMultiButton("spitalMode", {
            unionMode: C,
            differenceMode: M,
          }),
          this._addMultiButton("bringToMode", {
            sendToBackMode: T,
            bringToFrontMode: k,
          }),
          this._addButton("copyLayerMode", new L.Control.PMButton(S)),
          this._addButton("lineSimplificationMode", new L.Control.PMButton(h)),
          this._addButton("pinningOption", new L.Control.PMButton(x)),
          this._addButton("snappingOption", new L.Control.PMButton(w)),
          this._addButton("autoTracingOption", new L.Control.PMButton(I)),
          this._addButton("snapGuidesOption", new L.Control.PMButton(f));
      },
      _showHideButtons() {
        if (!this.isVisible) return;
        this.removeControls(), (this.isVisible = !0);
        let t = this.getButtons(),
          e = [];
        this.options.drawControls === !1 &&
          (e = e.concat(Object.keys(t).filter((i) => !t[i]._button.tool))),
          this.options.editControls === !1 &&
            (e = e.concat(
              Object.keys(t).filter((i) => t[i]._button.tool === "edit")
            )),
          this.options.optionsControls === !1 &&
            (e = e.concat(
              Object.keys(t).filter((i) => t[i]._button.tool === "options")
            )),
          this.options.customControls === !1 &&
            (e = e.concat(
              Object.keys(t).filter((i) => t[i]._button.tool === "custom")
            ));
        for (let i in t) {
          let r = !0;
          if (this._multiButtons[i]) {
            let n = this.buttons[i];
            if (!this.options[n._activeMode]) {
              let a = !1;
              for (let s in this._multiButtons[i])
                if (s !== i && this.options[s]) {
                  (a = !0),
                    (n._button = this._multiButtons[i][s]._button),
                    (n._activeMode = s);
                  break;
                }
              a || (r = !1);
            }
          }
          if (r && this.options[i] && e.indexOf(i) === -1) {
            let n = t[i]._button.tool;
            n || (n = "draw"),
              t[i].setPosition(this._getBtnPosition(n)),
              t[i].addTo(this.map);
          }
        }
      },
      _getBtnPosition(t) {
        return this.options.positions && this.options.positions[t]
          ? this.options.positions[t]
          : this.options.position;
      },
      setBlockPosition(t, e) {
        (this.options.positions[t] = e),
          this._showHideButtons(),
          this.changeControlOrder();
      },
      getBlockPositions() {
        return this.options.positions;
      },
      copyDrawControl(t, e) {
        if (e) typeof e != "object" && (e = { name: e });
        else throw new TypeError("Button has no name");
        let i = this._btnNameMapping(t);
        if (!e.name) throw new TypeError("Button has no name");
        if (this.buttons[e.name])
          throw new TypeError("Button with this name already exists");
        let r = this.map.pm.Draw.createNewDrawInstance(e.name, i);
        e = { ...this.buttons[i]._button, ...e };
        let n = this.createCustomControl(e);
        return { drawInstance: r, control: n };
      },
      createCustomControl(t) {
        if (!t.name) throw new TypeError("Button has no name");
        if (this.buttons[t.name])
          throw new TypeError("Button with this name already exists");
        t.onClick || (t.onClick = () => {}),
          t.afterClick || (t.afterClick = () => {}),
          t.toggle !== !1 && (t.toggle = !0),
          t.block && (t.block = t.block.toLowerCase()),
          (!t.block || t.block === "draw") && (t.block = ""),
          t.className
            ? t.className.indexOf("control-icon") === -1 &&
              (t.className = `control-icon ${t.className}`)
            : (t.className = "control-icon");
        let e = {
          tool: t.block,
          className: t.className,
          title: t.title || "",
          jsClass: t.name,
          onClick: t.onClick,
          afterClick: t.afterClick,
          doToggle: t.toggle,
          toggleStatus: !1,
          disableOtherButtons: t.disableOtherButtons ?? !0,
          disableByOtherButtons: t.disableByOtherButtons ?? !0,
          cssToggle: t.toggle,
          position: this.options.position,
          actions: t.actions || [],
          disabled: !!t.disabled,
        };
        this.options[t.name] !== !1 && (this.options[t.name] = !0);
        let i = this._addButton(t.name, new L.Control.PMButton(e));
        return this.changeControlOrder(), i;
      },
      controlExists(t) {
        return !!this.getButton(t);
      },
      getButton(t) {
        return this.getButtons()[t];
      },
      getButtonsInBlock(t) {
        let e = {};
        if (t)
          for (let i in this.getButtons()) {
            let r = this.getButtons()[i];
            (r._button.tool === t || (t === "draw" && !r._button.tool)) &&
              (e[i] = r);
          }
        return e;
      },
      changeControlOrder(t = []) {
        let e = this._shapeMapping(),
          i = [];
        t.forEach((a) => {
          e[a] ? i.push(e[a]) : i.push(a);
        });
        let r = this.getButtons(),
          n = {};
        i.forEach((a) => {
          r[a] && (n[a] = r[a]);
        }),
          Object.keys(r)
            .filter((a) => !r[a]._button.tool || r[a]._button.tool === "draw")
            .forEach((a) => {
              i.indexOf(a) === -1 && (n[a] = r[a]);
            }),
          Object.keys(r)
            .filter((a) => r[a]._button.tool === "edit")
            .forEach((a) => {
              i.indexOf(a) === -1 && (n[a] = r[a]);
            }),
          Object.keys(r)
            .filter((a) => r[a]._button.tool === "options")
            .forEach((a) => {
              i.indexOf(a) === -1 && (n[a] = r[a]);
            }),
          Object.keys(r)
            .filter((a) => r[a]._button.tool === "custom")
            .forEach((a) => {
              i.indexOf(a) === -1 && (n[a] = r[a]);
            }),
          Object.keys(r).forEach((a) => {
            i.indexOf(a) === -1 && (n[a] = r[a]);
          }),
          (this.map.pm.Toolbar.buttons = n),
          this._showHideButtons();
      },
      getControlOrder() {
        let t = this.getButtons(),
          e = [];
        for (let i in t) e.push(i);
        return e;
      },
      changeActionsOfControl(t, e) {
        let i = this._btnNameMapping(t);
        if (!i) throw new TypeError("No name passed");
        if (!e) throw new TypeError("No actions passed");
        if (!this.buttons[i])
          throw new TypeError("Button with this name not exists");
        (this.buttons[i]._button.actions = e), this.changeControlOrder();
      },
      setButtonDisabled(t, e) {
        let i = this._btnNameMapping(t);
        e ? this.buttons[i].disable() : this.buttons[i].enable();
      },
      _shapeMapping() {
        return {
          Marker: "drawMarker",
          Circle: "drawCircle",
          Polygon: "drawPolygon",
          Rectangle: "drawRectangle",
          Polyline: "drawPolyline",
          Line: "drawPolyline",
          CircleMarker: "drawCircleMarker",
          Text: "drawText",
          CustomShape: "drawCustomShape",
          Edit: "editMode",
          Drag: "dragMode",
          Cut: "cutPolygon",
          Removal: "removalMode",
          Rotate: "rotateMode",
          Snap: "snappingOption",
          Pin: "pinningOption",
          Split: "splitMode",
          Scale: "scaleMode",
          AutoTrace: "autoTracingOption",
          CutCircle: "cutCircle",
          SnapGuides: "snapGuidesOption",
          CopyLayer: "copyLayerMode",
        };
      },
      _btnNameMapping(t) {
        let e = this._shapeMapping();
        return e[t] ? e[t] : t;
      },
    }),
    gu = du,
    _u = Q(Ie()),
    mu = {
      _initSnappableMarkers() {
        (this.options.snapDistance = this.options.snapDistance || 30),
          (this.options.snapSegment =
            this.options.snapSegment === void 0
              ? !0
              : this.options.snapSegment),
          this._assignEvents(this._markers),
          this._layer.off("pm:dragstart", this._unsnap, this),
          this._layer.on("pm:dragstart", this._unsnap, this);
      },
      _disableSnapping() {
        this._layer.off("pm:dragstart", this._unsnap, this);
      },
      _assignEvents(t) {
        t.forEach((e) => {
          if (Array.isArray(e)) {
            this._assignEvents(e);
            return;
          }
          e.off("drag", this._handleSnapping, this),
            e.on("drag", this._handleSnapping, this),
            e.off("dragend", this._cleanupSnapping, this),
            e.on("dragend", this._cleanupSnapping, this);
        });
      },
      _cleanupSnapping(t) {
        if (t) {
          let e = t.target;
          e._snapped = !1;
        }
        delete this._snapList,
          this.throttledList &&
            (this._map.off("layeradd", this.throttledList, this),
            (this.throttledList = void 0)),
          this._map.off("layerremove", this._handleSnapLayerRemoval, this),
          this.debugIndicatorLines &&
            this.debugIndicatorLines.forEach((e) => {
              e.remove();
            });
      },
      _handleThrottleSnapping() {
        this.throttledList && this._createSnapList();
      },
      _handleSnapping(t) {
        var o, l, u;
        let e = t.target;
        if (
          ((e._snapped = !1),
          this.throttledList ||
            (this.throttledList = L.Util.throttle(
              this._handleThrottleSnapping,
              100,
              this
            )),
          ((o = t == null ? void 0 : t.originalEvent) == null
            ? void 0
            : o.altKey) ||
            ((u = (l = this._map) == null ? void 0 : l.pm) == null
              ? void 0
              : u.Keyboard.isAltKeyPressed()) ||
            (this._snapList === void 0 &&
              (this._createSnapList(),
              this._map.off("layeradd", this.throttledList, this),
              this._map.on("layeradd", this.throttledList, this)),
            this._snapList.length <= 0))
        )
          return !1;
        let i = this._calcClosestLayer(e.getLatLng(), this._snapList);
        if (Object.keys(i).length === 0) return !1;
        let r =
            i.layer instanceof L.Marker ||
            i.layer instanceof L.CircleMarker ||
            !this.options.snapSegment,
          n;
        r ? (n = i.latlng) : (n = this._checkPrioritiySnapping(i));
        let a = this.options.snapDistance,
          s = {
            marker: e,
            shape: this._shape,
            snapLatLng: n,
            segment: i.segment,
            layer: this._layer,
            workingLayer: this._layer,
            layerInteractedWith: i.layer,
            distance: i.distance,
          };
        if (
          (this._fireSnapDrag(s.marker, s),
          this._fireSnapDrag(this._layer, s),
          i.distance < a)
        ) {
          (e._orgLatLng = e.getLatLng()),
            e.setLatLng(n),
            (e._snapped = !0),
            (e._snapInfo = s);
          let p = () => {
              (this._snapLatLng = n),
                this._fireSnap(e, s),
                this._fireSnap(this._layer, s);
            },
            c = this._snapLatLng || {},
            b = n || {};
          (c.lat !== b.lat || c.lng !== b.lng) && p();
        } else
          this._snapLatLng &&
            (this._unsnap(s),
            (e._snapped = !1),
            (e._snapInfo = void 0),
            this._fireUnsnap(s.marker, s),
            this._fireUnsnap(this._layer, s));
        return !0;
      },
      _createSnapList() {
        let t = [],
          e = [],
          i = this._map;
        i.off("layerremove", this._handleSnapLayerRemoval, this),
          i.on("layerremove", this._handleSnapLayerRemoval, this),
          i.eachLayer((r) => {
            if (
              (r instanceof L.Polyline ||
                r instanceof L.Marker ||
                r instanceof L.CircleMarker ||
                r instanceof L.ImageOverlay) &&
              r.options.snapIgnore !== !0
            ) {
              if (
                r.options.snapIgnore === void 0 &&
                ((!L.PM.optIn && r.options.pmIgnore === !0) ||
                  (L.PM.optIn && r.options.pmIgnore !== !1))
              )
                return;
              (r instanceof L.Circle || r instanceof L.CircleMarker) &&
              r.pm &&
              r.pm._hiddenPolyCircle
                ? t.push(r.pm._hiddenPolyCircle)
                : r instanceof L.ImageOverlay &&
                  (r = L.rectangle(r.getBounds())),
                t.push(r);
              let n = L.polyline([], { color: "red", pmIgnore: !0 });
              (n._pmTempLayer = !0),
                e.push(n),
                (r instanceof L.Circle || r instanceof L.CircleMarker) &&
                  e.push(n);
            }
          }),
          (t = t.filter((r) => this._layer !== r)),
          (t = t.filter((r) => r._latlng || (r._latlngs && Ji(r._latlngs)))),
          (t = t.filter((r) => !r._pmTempLayer)),
          this._otherSnapLayers
            ? (this._otherSnapLayers.forEach(() => {
                let r = L.polyline([], { color: "red", pmIgnore: !0 });
                (r._pmTempLayer = !0), e.push(r);
              }),
              (this._snapList = t.concat(this._otherSnapLayers)))
            : (this._snapList = t),
          (this.debugIndicatorLines = e);
      },
      _handleSnapLayerRemoval({ layer: t }) {
        if (!t._leaflet_id) return;
        let e = this._snapList.findIndex(
          (i) => i._leaflet_id === t._leaflet_id
        );
        e > -1 && this._snapList.splice(e, 1);
      },
      _calcClosestLayer(t, e) {
        return this._calcClosestLayers(t, e, 1)[0];
      },
      _calcClosestLayers(t, e, i = 1) {
        let r = [],
          n = {};
        e.forEach((s, o) => {
          if (s._parentCopy && s._parentCopy === this._layer) return;
          let l = this._calcLayerDistances(t, s);
          if (
            ((l.distance = Math.floor(l.distance)), this.debugIndicatorLines)
          ) {
            if (!this.debugIndicatorLines[o]) {
              let u = L.polyline([], { color: "red", pmIgnore: !0 });
              (u._pmTempLayer = !0), (this.debugIndicatorLines[o] = u);
            }
            this.debugIndicatorLines[o].setLatLngs([t, l.latlng]);
          }
          i === 1 && (n.distance === void 0 || l.distance - 5 <= n.distance)
            ? (l.distance + 5 < n.distance && (r = []),
              (n = l),
              (n.layer = s),
              r.push(n))
            : i !== 1 && ((n = {}), (n = l), (n.layer = s), r.push(n));
        }),
          i !== 1 && (r = r.sort((s, o) => s.distance - o.distance)),
          i === -1 && (i = r.length);
        let a = this._getClosestLayerByPriority(r, i);
        return L.Util.isArray(a) ? a : [a];
      },
      _calcLayerDistances(t, e) {
        let i = this._map,
          r = e instanceof L.Marker || e instanceof L.CircleMarker,
          n = e instanceof L.Polygon,
          a = t;
        if (r) {
          let s = e.getLatLng();
          return { latlng: { ...s }, distance: this._getDistance(i, s, a) };
        }
        return this._calcLatLngDistances(a, e.getLatLngs(), i, n);
      },
      _calcLatLngDistances(t, e, i, r = !1) {
        let n,
          a,
          s,
          o = (l) => {
            l.forEach((u, p) => {
              if (Array.isArray(u)) {
                o(u);
                return;
              }
              if (this.options.snapSegment) {
                let c = u,
                  b;
                r
                  ? (b = p + 1 === l.length ? 0 : p + 1)
                  : (b = p + 1 === l.length ? void 0 : p + 1);
                let x = l[b];
                if (x) {
                  let w = this._getDistanceToSegment(i, t, c, x);
                  (a === void 0 || w < a) && ((a = w), (s = [c, x]));
                }
              } else {
                let c = this._getDistance(i, t, u);
                (a === void 0 || c < a) && ((a = c), (n = u));
              }
            });
          };
        return (
          o(e),
          this.options.snapSegment
            ? {
                latlng: { ...this._getClosestPointOnSegment(i, t, s[0], s[1]) },
                segment: s,
                distance: a,
              }
            : { latlng: n, distance: a }
        );
      },
      _getClosestLayerByPriority(t, e = 1) {
        t = t.sort((s, o) => s._leaflet_id - o._leaflet_id);
        let i = [
            "Marker",
            "CircleMarker",
            "Circle",
            "Line",
            "Polygon",
            "Rectangle",
          ],
          r = this._map.pm.globalOptions.snappingOrder || [],
          n = 0,
          a = {};
        return (
          r.concat(i).forEach((s) => {
            a[s] || ((n += 1), (a[s] = n));
          }),
          t.sort(jl("instanceofShape", a)),
          e === 1 ? t[0] || {} : t.slice(0, e)
        );
      },
      _checkPrioritiySnapping(t) {
        let e = this._map,
          i = t.segment[0],
          r = t.segment[1],
          n = t.latlng,
          a = this._getDistance(e, i, n),
          s = this._getDistance(e, r, n),
          o = a < s ? i : r,
          l = a < s ? a : s;
        if (this.options.snapMiddle) {
          let c = L.PM.Utils.calcMiddleLatLng(e, i, r),
            b = this._getDistance(e, c, n);
          b < a && b < s && ((o = c), (l = b));
        }
        let u = this.options.snapDistance,
          p;
        return l < u ? (p = o) : (p = n), { ...p };
      },
      _unsnap() {
        delete this._snapLatLng;
      },
      _getClosestPointOnSegment(t, e, i, r) {
        let n = t.getMaxZoom();
        n === 1 / 0 && (n = t.getZoom());
        let a = t.project(e, n),
          s = t.project(i, n),
          o = t.project(r, n),
          l = L.LineUtil.closestPointOnSegment(a, s, o);
        return t.unproject(l, n);
      },
      _getDistanceToSegment(t, e, i, r) {
        let n = t.latLngToContainerPoint(e),
          a = t.latLngToContainerPoint(i),
          s = t.latLngToContainerPoint(r);
        return L.LineUtil.pointToSegmentDistance(n, a, s);
      },
      _getDistance(t, e, i) {
        return t
          .latLngToContainerPoint(e)
          .distanceTo(t.latLngToContainerPoint(i));
      },
    },
    yn = mu,
    Ln = 6378137;
  function fu(t) {
    return So(
      t,
      function (e, i) {
        return e + yu(i);
      },
      0
    );
  }
  function yu(t) {
    var e = 0,
      i;
    switch (t.type) {
      case "Polygon":
        return bn(t.coordinates);
      case "MultiPolygon":
        for (i = 0; i < t.coordinates.length; i++) e += bn(t.coordinates[i]);
        return e;
      case "Point":
      case "MultiPoint":
      case "LineString":
      case "MultiLineString":
        return 0;
    }
    return 0;
  }
  function bn(t) {
    var e = 0;
    if (t && t.length > 0) {
      e += Math.abs(Cn(t[0]));
      for (var i = 1; i < t.length; i++) e -= Math.abs(Cn(t[i]));
    }
    return e;
  }
  function Cn(t) {
    var e,
      i,
      r,
      n,
      a,
      s,
      o,
      l = 0,
      u = t.length;
    if (u > 2) {
      for (o = 0; o < u; o++)
        o === u - 2
          ? ((n = u - 2), (a = u - 1), (s = 0))
          : o === u - 1
          ? ((n = u - 1), (a = 0), (s = 1))
          : ((n = o), (a = o + 1), (s = o + 2)),
          (e = t[n]),
          (i = t[a]),
          (r = t[s]),
          (l += (Zi(r[0]) - Zi(e[0])) * Math.sin(Zi(i[1])));
      l = (l * Ln * Ln) / 2;
    }
    return l;
  }
  function Zi(t) {
    return (t * Math.PI) / 180;
  }
  var Lu = {
      defaultOptions: {
        units: {
          metric: {
            distance: [
              {
                unit: "cm",
                calculation: (t) => Math.round(t * 100 * 100) / 100,
                until: 1,
              },
              {
                unit: "m",
                calculation: (t) => Math.round(t * 100) / 100,
                until: 1e3,
              },
              {
                unit: "km",
                calculation: (t) => Math.round((t / 1e3) * 100) / 100,
              },
            ],
            area: [
              {
                unit: "cm&#xb2;",
                calculation: (t) => Math.round(t * 1e4 * 100) / 100,
                until: 1,
              },
              {
                unit: "m&#xb2;",
                calculation: (t) => Math.round(t * 100) / 100,
                until: 1e4,
              },
              {
                unit: "ha",
                calculation: (t) => Math.round((t / 1e4) * 100) / 100,
                until: 1e6,
              },
              {
                unit: "km&#xb2;",
                calculation: (t) => Math.round((t / 1e6) * 100) / 100,
              },
            ],
          },
          imperial: {
            distance: [
              {
                unit: "in",
                calculation: (t) => Math.round(t * 39.37 * 100) / 100,
                until: 0.3048,
              },
              {
                unit: "ft",
                calculation: (t) => Math.round(t * 3.281 * 100) / 100,
                until: 0.9144,
              },
              {
                unit: "yd",
                calculation: (t) => Math.round(t * 1.094 * 100) / 100,
                until: 1609.344,
              },
              {
                unit: "m",
                calculation: (t) => Math.round((t / 1609) * 100) / 100,
              },
            ],
            area: [
              {
                unit: "in&#xb2;",
                calculation: (t) => Math.round(t * 1550 * 100) / 100,
                until: 0.092903,
              },
              {
                unit: "ft&#xb2;",
                calculation: (t) => Math.round(t * 10.764 * 100) / 100,
                until: 0.836127,
              },
              {
                unit: "yd&#xb2;",
                calculation: (t) => Math.round(t * 1.196 * 100) / 100,
                until: 2591994816e-3,
              },
              {
                unit: "m&#xb2;",
                calculation: (t) => Math.round((t / 259e4) * 100) / 100,
              },
            ],
          },
        },
      },
      initMeasurement() {
        let t = this.options.measurements;
        t &&
          t.measurement &&
          (t.showTooltip || t.showTooltipOnHover) &&
          L.Util.setOptions(this, this.defaultOptions);
      },
      _calcMeasurement(t) {
        let e = this.options.measurements;
        if (e && e.measurement && (e.showTooltip || e.showTooltipOnHover)) {
          if (!t.pm) return {};
          this._map || (this._map = t._map), t.pm._map || (t.pm._map = t._map);
          let i = {};
          return (
            t instanceof L.Marker ||
              (!this.options[this._editableOption] &&
                t.pm._shape === "CircleMarker") ||
              (t.pm._shape === "Polygon" && t instanceof L.Polyline
                ? (i = this.calcMeasurement(
                    L.polygon(t.getLatLngs()),
                    this._map
                  ))
                : (i = this.calcMeasurement(t, this._map))),
            (t.pm.measurements = i),
            t.pm.measurements
          );
        }
        return {};
      },
      calcMeasurement(t, e) {
        let i = {};
        return (
          t instanceof L.Rectangle
            ? (i = this._measureRectangle(t, e))
            : t instanceof L.Polygon
            ? (i = this._measurePolygon(t, e))
            : t instanceof L.Polyline
            ? (i = this._measurePolyline(t, e))
            : t instanceof L.CircleMarker && (i = this._measureCircle(t, e)),
          i
        );
      },
      showMeasurementTooltip(t, e) {
        this.unbindTooltips(), t.unbindTooltip();
        let i = this.options.measurements;
        if (i && i.measurement && (i.showTooltip || i.showTooltipOnHover)) {
          let r = {};
          i.totalLength &&
            (r.totalLength = this._createInfoField(
              N("measurements.totalLength"),
              this._formatDistanceToString(t.pm.measurements.distance)
            )),
            i.segmentLength &&
              (t.pm.measurements.segmentdistance
                ? (r.segmentLength = this._createInfoField(
                    N("measurements.segmentLength"),
                    this._formatDistanceToString(
                      t.pm.measurements.segmentdistance
                    )
                  ))
                : (t.pm.measurements.segmentdistanceBefore ||
                    t.pm.measurements.segmentdistanceAfter) &&
                  ((r.segmentLength = ""),
                  t.pm.measurements.segmentdistanceBefore &&
                    (r.segmentLength += this._createInfoField(
                      N("measurements.segmentLength"),
                      this._formatDistanceToString(
                        t.pm.measurements.segmentdistanceBefore
                      ),
                      t.pm.measurements.segmentdistanceAfter
                    )),
                  t.pm.measurements.segmentdistanceAfter &&
                    (r.segmentLength += this._createInfoField(
                      N("measurements.segmentLength"),
                      this._formatDistanceToString(
                        t.pm.measurements.segmentdistanceAfter
                      )
                    )))),
            i.area &&
              (r.area = this._createInfoField(
                N("measurements.area"),
                this._formatAreaToString(t.pm.measurements.area)
              )),
            i.radius &&
              (r.radius = this._createInfoField(
                N("measurements.radius"),
                this._formatDistanceToString(t.pm.measurements.radius)
              )),
            i.perimeter &&
              (r.perimeter = this._createInfoField(
                N("measurements.perimeter"),
                this._formatDistanceToString(t.pm.measurements.distance)
              )),
            i.height &&
              (r.height = this._createInfoField(
                N("measurements.height"),
                this._formatDistanceToString(t.pm.measurements.height)
              )),
            i.width &&
              (r.width = this._createInfoField(
                N("measurements.width"),
                this._formatDistanceToString(t.pm.measurements.width)
              )),
            i.coordinates &&
              (e &&
                (r.coordinatesMarker = this._createInfoField(
                  N("measurements.coordinatesMarker"),
                  this._formatLatLng(e.getLatLng())
                )),
              t.getLatLng &&
                (r.coordinates = this._createInfoField(
                  N("measurements.coordinates"),
                  this._formatLatLng(t.getLatLng())
                )));
          let n = [];
          switch (t.pm._shape) {
            case "Rectangle":
              (n = ["area", "perimeter", "height", "width"]),
                e && n.push("coordinatesMarker");
              break;
            case "Polygon":
              (n = ["area", "perimeter"]),
                e && (n.push("segmentLength"), n.push("coordinatesMarker"));
              break;
            case "Line":
              (n = ["totalLength"]),
                e && (n.push("segmentLength"), n.push("coordinatesMarker"));
              break;
            case "Circle":
              (n = ["radius", "area", "perimeter"]),
                e && n.push("coordinatesMarker");
              break;
            case "Marker":
              n = ["coordinates"];
              break;
            case "CircleMarker":
              this.options[this._editableOption]
                ? ((n = ["radius", "area", "perimeter"]),
                  e && n.push("coordinatesMarker"))
                : (n = ["coordinates"]);
              break;
          }
          let a = "<p class='leaflet-geoman-measurements'>";
          return (
            n.forEach((s, o) => {
              r[s] && ((a += r[s]), o < n.length && (a += "<br>"));
            }),
            (a += "</p>"),
            a === "<p class='leaflet-geoman-measurements'></p>" && (a = ""),
            e && i.showTooltip && this.setTooltip(a, e),
            a
          );
        }
        return "";
      },
      addMeasurementTooltipToLayer(t) {
        this.unbindTooltips(), t.unbindTooltip();
        let e = this.options.measurements;
        if (e && e.measurement && e.showTooltipOnHover) {
          this._calcMeasurement(t);
          let i = this.showMeasurementTooltip(t);
          if (!i) return;
          t
            .bindTooltip("", {
              offset: L.point(0, 10),
              direction: "bottom",
              opacity: 0.8,
            })
            .openTooltip(),
            t.setTooltipContent(i);
        }
      },
      _createInfoField(t, e, i = !1) {
        if (e) {
          let r = `<strong>${t}: </strong>${e}`;
          return i ? `${r}<br>` : r;
        }
        return "";
      },
      _measurePolygon(t, e) {
        let i = [],
          r = (l) => {
            if (Array.isArray(l) && l.length > 0 && Array.isArray(l[0]))
              l.forEach((u) => {
                r(u);
              });
            else {
              let u = l;
              if ((u.push(u[0]), u.length > 0)) {
                let p = this._measureDistance(u, e),
                  c = this._measureDistance(u.slice(-3, -1), e);
                if (u.length >= 3) {
                  let b = this._measureArea(u);
                  i.push({ distance: p, segmentdistance: c, area: b });
                }
                i.push({ distance: p, segmentdistance: c });
              }
            }
          },
          n = L.polygon(t.getLatLngs());
        r(n.getLatLngs());
        let a, s, o;
        return (
          i.forEach((l, u) => {
            u === 0
              ? (l.area && (a = l.area),
                l.distance && (s = l.distance),
                l.segmentdistance && (o = l.segmentdistance))
              : (l.area && a && (a -= l.area),
                l.distance && s && (s += l.distance));
          }),
          a
            ? { distance: s, segmentdistance: o, area: a }
            : { segmentdistance: o, area: a }
        );
      },
      _measureRectangle(t, e) {
        var l;
        let { distance: i, area: r } = this._measurePolygon(t, e),
          n;
        if (t.pm) n = (l = t.pm) == null ? void 0 : l._findCorners();
        else {
          let u = this._layer.getBounds(),
            p = u.getNorthWest(),
            c = u.getNorthEast(),
            b = u.getSouthEast(),
            x = u.getSouthWest();
          n = [p, c, b, x];
        }
        let a = JSON.parse(JSON.stringify(n)),
          s = e.distance(L.latLng(a[1]), L.latLng(a[2])),
          o = e.distance(L.latLng(a[0]), L.latLng(a[1]));
        return { height: s, width: o, distance: i, area: r };
      },
      _measurePolyline(t, e) {
        let i = JSON.parse(JSON.stringify(t.getLatLngs().flat()));
        if (i.length > 0) {
          let r = this._measureDistance(i, e),
            n = this._measureDistance(i.slice(-2), e);
          return { distance: r, segmentdistance: n };
        }
        return {};
      },
      _measureCircle(t, e) {
        let i;
        t instanceof L.Circle
          ? (i = t.getRadius())
          : (i = L.PM.Utils.pxRadiusToMeterRadius(
              t.getRadius(),
              e,
              t.getLatLng()
            ));
        let r = i ** 2 * Math.PI,
          n = 2 * i * Math.PI;
        return { area: r, distance: n, radius: i };
      },
      _measureDistance(t, e) {
        let i = 0,
          r = null;
        return (
          t.forEach((n) => {
            n && r && (i += e.distance(r, n)), (r = n);
          }),
          i
        );
      },
      _measureArea(t) {
        let e = L.polygon(t);
        return fu(e.toGeoJSON(15));
      },
      _formatDistanceToString(t) {
        if (!t) return "";
        let e = this._formatDistance(t);
        return `${Number(e.value).toLocaleString() + e.unit}`;
      },
      _formatDistance(t) {
        if (!t) return { value: 0, unit: "m" };
        this.options.units || this.initMeasurement();
        let e = this.options.units[this.options.measurements.displayFormat];
        if (e.distance.length > 0) {
          let i = e.distance,
            r = this._formatUnit(t, i);
          return { value: r.calculation(t), unit: r.unit };
        }
        return t < 1e3
          ? { value: Math.round(t), unit: "m" }
          : { value: Math.round(((t / 1e3) * 100) / 100), unit: "km" };
      },
      _formatAreaToString(t) {
        if (!t) return "";
        let e = this._formatArea(t);
        return `${Number(e.value).toLocaleString() + e.unit}`;
      },
      _formatArea(t) {
        if (!t) return "";
        let e = this.options.units[this.options.measurements.displayFormat];
        if (e.area.length > 0) {
          let i = e.area,
            r = this._formatUnit(t, i);
          return { value: r.calculation(t), unit: r.unit };
        }
        return t < 1e3
          ? { value: Math.round(t * 100) / 100, unit: "m&#xb2;" }
          : { value: Math.round((t / 1e6) * 100) / 100, unit: "km&#xb2;" };
      },
      _formatUnit(t, e) {
        let i = null;
        if (
          (e
            .filter((r) => r.until)
            .forEach((r) => {
              t < r.until && (i == null || i.until > r.until) && (i = r);
            }),
          !i)
        ) {
          let r = e.filter((n) => !n.until);
          r.length > 0 ? (i = r[0]) : (i = e[0]);
        }
        return i.calculation || (i.calculation = (r) => r), i;
      },
      setTooltip(t, e) {
        if (!t) return;
        e.getTooltip() ||
          (this.unbindTooltips(),
          e
            .bindTooltip("", {
              permanent: !0,
              offset: L.point(0, 10),
              direction: "bottom",
              opacity: 0.8,
            })
            .openTooltip(),
          (this._bindedTooltipMarkes = [e]));
        let i = e.getTooltip().getContent();
        (i =
          i
            .replace(/<p class='leaflet-geoman-measurements'>.*?<\/p>/, "")
            .trim() + t),
          e.setTooltipContent(i);
      },
      unbindTooltips() {
        this._bindedTooltipMarkes &&
          this._bindedTooltipMarkes.forEach((t) => {
            t.unbindTooltip();
          });
      },
      _formatLatLng(t) {
        return t ? `Lat: ${t.lat.toFixed(6)}, Lon: ${t.lng.toFixed(6)}` : "";
      },
    },
    Yi = Lu;
  function ke(t) {
    var e,
      i,
      r = { type: "FeatureCollection", features: [] };
    if (
      (t.type === "Feature" ? (i = t.geometry) : (i = t),
      i.type === "LineString")
    )
      e = [i.coordinates];
    else if (i.type === "MultiLineString") e = i.coordinates;
    else if (i.type === "MultiPolygon") e = [].concat.apply([], i.coordinates);
    else if (i.type === "Polygon") e = i.coordinates;
    else
      throw new Error(
        "Input must be a LineString, MultiLineString, Polygon, or MultiPolygon Feature or Geometry"
      );
    return (
      e.forEach(function (n) {
        e.forEach(function (a) {
          for (var s = 0; s < n.length - 1; s++)
            for (var o = s; o < a.length - 1; o++)
              if (
                !(
                  n === a &&
                  (Math.abs(s - o) === 1 ||
                    (s === 0 &&
                      o === n.length - 2 &&
                      n[s][0] === n[n.length - 1][0] &&
                      n[s][1] === n[n.length - 1][1]))
                )
              ) {
                var l = bu(
                  n[s][0],
                  n[s][1],
                  n[s + 1][0],
                  n[s + 1][1],
                  a[o][0],
                  a[o][1],
                  a[o + 1][0],
                  a[o + 1][1]
                );
                l && r.features.push(Xt([l[0], l[1]]));
              }
        });
      }),
      r
    );
  }
  function bu(t, e, i, r, n, a, s, o) {
    var l,
      u,
      p,
      c,
      b,
      x = { x: null, y: null, onLine1: !1, onLine2: !1 };
    return (
      (l = (o - a) * (i - t) - (s - n) * (r - e)),
      l === 0
        ? x.x !== null && x.y !== null
          ? x
          : !1
        : ((u = e - a),
          (p = t - n),
          (c = (s - n) * u - (o - a) * p),
          (b = (i - t) * u - (r - e) * p),
          (u = c / l),
          (p = b / l),
          (x.x = t + u * (i - t)),
          (x.y = e + u * (r - e)),
          u >= 0 && u <= 1 && (x.onLine1 = !0),
          p >= 0 && p <= 1 && (x.onLine2 = !0),
          x.onLine1 && x.onLine2 ? [x.x, x.y] : !1)
    );
  }
  var Cu = Q(vt()),
    Mn = Q(vt()),
    vn = (t, e) => {
      let i = null;
      for (let r in t) (i === null || t[r] < t[i]) && !e.includes(r) && (i = r);
      return i;
    },
    Mu = (t, e, i) => {
      let r = {};
      (r[i] = "Infinity"), (r = Object.assign(r, t[e]));
      let n = { endNode: null };
      for (let u in t[e]) n[u] = e;
      let a = [],
        s = vn(r, a);
      for (; s; ) {
        let u = r[s],
          p = t[s];
        if (!r[i] || r[i] > u) {
          for (let c in p)
            if (String(c) !== String(e)) {
              let b = u + p[c];
              (!r[c] || r[c] > b) &&
                (!r[i] || r[i] > b) &&
                ((r[c] = b), (n[c] = s));
            }
        }
        a.push(s), (s = vn(r, a));
      }
      let o = [i],
        l = n[i];
      for (; l; ) o.push(l), (l = n[l]);
      return o.reverse(), { distance: r[i], path: o };
    },
    bt = {},
    ie = {};
  function vu(t, e) {
    return (
      t.forEach((i) => {
        let r = i.getLatLngs(),
          n = (a, s, o) => {
            let l = [].concat(o);
            if (L.Util.isArray(a)) {
              l.push(s), a.forEach((c, b) => n(c, b, l));
              return;
            }
            bt[a.toString()] || (bt[a.toString()] = {});
            let u = l.length > 0 ? (0, Mn.default)(r, l) : r,
              p = u[s + 1];
            if ((!p && i instanceof L.Polygon && (p = u[0]), p)) {
              let c = e.distance(a, p);
              (bt[a.toString()][p.toString()] = c),
                bt[p.toString()] || (bt[p.toString()] = {}),
                (bt[p.toString()][a.toString()] = c),
                (ie[p.toString()] = p);
            }
            ie[a.toString()] = a;
          };
        r.forEach((a, s) => n(a, s, []));
      }),
      bt
    );
  }
  function ku() {
    (bt = {}), (ie = {});
  }
  function ti(t, e, i, r) {
    t || ((t = bt), (e = ie));
    let n = i.getLatLngs(),
      a = (s, o, l) => {
        let u = [].concat(l);
        if (L.Util.isArray(s)) {
          u.push(o), s.forEach((x, w) => a(x, w, u));
          return;
        }
        let p = s.toString();
        t[p] || (t[p] = {});
        let c = u.length > 0 ? (0, Mn.default)(n, u) : n,
          b = c[o + 1];
        if ((!b && i instanceof L.Polygon && (b = c[0]), b)) {
          let x = b.toString();
          if (p !== x) {
            let w = r.distance(s, b);
            (t[p][b.toString()] = w),
              t[b.toString()] || (t[b.toString()] = {}),
              (t[b.toString()][p] = w),
              (e[b.toString()] = b);
          }
        }
        e[p] = s;
      };
    n.forEach((s, o) => a(s, o, []));
  }
  function Eu(t, e, i, r, n, a) {
    n || ((n = JSON.parse(JSON.stringify(bt))), (a = { ...ie }));
    let s = Mu(n, t.toString(), e.toString());
    if (s.distance === "Infinity") return [];
    let o = [];
    return (
      s.path.forEach((l) => {
        o.push(a[l]);
      }),
      o
    );
  }
  function Xi() {
    return { graph: JSON.parse(JSON.stringify(bt)), graphData: { ...ie } };
  }
  var xu = {
      _enableAutoTracing(t) {
        this._snapList || this._createSnapList(), (this._completeIncluded = []);
        let e = this._createPathData(t);
        e != null &&
          e.clostestData &&
          (this.throttleAutoTracingViewPortUpdate ||
            (this.throttleAutoTracingViewPortUpdate = L.Util.throttle(
              this._addViewportToPathData,
              100,
              this
            )),
          this.throttleAutoTracingMouseMove ||
            (this.throttleAutoTracingMouseMove = L.Util.throttle(
              this._autoTraceCalculatePath,
              10,
              this
            )),
          (this._autoTraceEnabled = !0),
          (this._autoTraceCoords = []),
          (this._autoTraceTempCoords = []),
          (this._autoTraceStartPoint = L.latLng(e.clostestData.latlng)),
          this._autoTraceCoords.push(this._autoTraceStartPoint),
          (this._hintMarker._latlng = this._autoTraceStartPoint),
          this._map.on("moveend", this._autoTraceMapMove, this),
          this._map.on(
            "pm:globaloptionschanged",
            this._onAutoTraceGlobalOptionChanged,
            this
          ),
          this._fireAutoTraceEnable(this._map));
      },
      _disableAutoTracing() {
        let t = this._autoTraceEnabled;
        (this._autoTraceEnabled = !0),
          (this._autoTraceCoords = []),
          (this._autoTraceTempCoords = []),
          (this._autoTraceCoords = []),
          (this._autoTraceTempCoords = []),
          (this._autoTraceEnabled = !1),
          (this._autoTraceStartPoint = void 0),
          (this._autoTraceCurrentSnapLatLng = void 0),
          this._hintline.setLatLngs([]),
          this._map.off(
            "pm:globaloptionschanged",
            this._onAutoTraceGlobalOptionChanged,
            this
          ),
          t && this._traceList && this._fireAutoTraceDisable(this._map),
          this._map.off("moveend", this._autoTraceMapMove, this),
          (this._traceList = null),
          (this._completeIncluded = []);
      },
      _onAutoTraceGlobalOptionChanged() {
        var t, e;
        !(
          (e = (t = this._map.pm) == null ? void 0 : t.globalOptions) != null &&
          e.autoTracing
        ) &&
          this._autoTraceEnabled &&
          this._disableAutoTracing();
      },
      _autoTraceMapMove() {
        this._map.getZoom() >= (this.options.autoTraceMaxZoom || 10) &&
          this.throttleAutoTracingViewPortUpdate();
      },
      _autoTraceMouseMove(t) {
        (this._lastMouseLatLng = t), this.throttleAutoTracingMouseMove();
      },
      _autoTraceCalculatePath(t) {
        var i;
        if (!this.options.autoTraceUpdateOnMouseMove && !t) return !1;
        let e = this._lastMouseLatLng;
        if (this._autoTraceStartPoint) {
          let r = this._layer.getLatLngs();
          if (!r || !r.length) return this._resetAutoTraceValues(), !1;
          let n = r[r.length - 1],
            a = Xi(),
            s = this._getSegementsOfPoint(L.latLng(e), a.graph, a.graphData);
          if (!s) return this._resetAutoTraceValues(), !1;
          if (s.distanceOrgLatLng > (this.options.autoTraceMaxDistance || 20))
            return !1;
          let o = L.latLng(s.latlng);
          if (!a.graph) return this._resetAutoTraceValues(), !1;
          if (
            ((this._snappedGraphData = []),
            (i = s.closestArray) == null ? void 0 : i.length)
          )
            for (let l of s.closestArray) {
              let u = L.polyline([l[1], o, l[0]]);
              ti(a.graph, a.graphData, u, this._map),
                this._snappedGraphData.push(u);
            }
          else return this._resetAutoTraceValues(), !1;
          if (
            ((this._autoTraceTempCoords = Eu(
              n,
              o,
              null,
              this._map,
              a.graph,
              a.graphData
            )),
            (this._autoTraceTempCoords = this._autoTraceTempCoords.slice(1)),
            !this._autoTraceTempCoords ||
              this._autoTraceTempCoords.length === 0)
          )
            return this._resetAutoTraceValues(), !1;
          if (!this.options.allowSelfIntersection) {
            let l = L.polyline([
              ...this._layer.getLatLngs(),
              ...this._autoTraceTempCoords,
            ]);
            if (ke(l.toGeoJSON(15)).features.length > 0)
              return this._resetAutoTraceValues(), !1;
          }
          return (
            this._hintline.setLatLngs([n, ...this._autoTraceTempCoords]),
            this._fireAutoTraceLineChange(
              this._map,
              this._hintline.getLatLngs()
            ),
            (this._autoTraceCurrentSnapLatLng = o),
            !0
          );
        }
        return this._resetAutoTraceValues(), !1;
      },
      _addAutoTraceLatLngs(t = !1) {
        if (this._autoTraceTempCoords.length > 0) {
          let e =
            this._autoTraceCurrentSnapLatLng || this._hintMarker.getLatLng();
          this._autoTraceTempCoords.forEach((i) => {
            (t || !e.equals(i)) &&
              (this._layer.addLatLng(i), this._autoTraceCoords.push(i));
          }),
            (this._autoTraceTempCoords = []);
        }
        if (this._autoTraceCurrentSnapLatLng) {
          this._createPathData(this._autoTraceCurrentSnapLatLng);
          for (let e of this._snappedGraphData) ti(null, null, e, this._map);
        }
      },
      _removeAutoTraceLatLng(t, e) {
        this._autoTraceEnabled &&
          this._autoTraceStartPoint &&
          (this._resetAutoTraceValues(), this._createPathData(e));
      },
      _resetAutoTraceValues() {
        (this._autoTraceCurrentSnapLatLng = void 0),
          (this._autoTraceTempCoords = []),
          this._hintline.setLatLngs([]);
      },
      _getAutoTraceCoords() {
        return this._autoTraceCoords;
      },
      _intersection(t, e) {
        return e instanceof L.Polyline && !(e instanceof L.Polygon)
          ? wt(t, e.toGeoJSON(15))
          : Ui(t, e.toGeoJSON(15));
      },
      _addViewportToPathData() {
        let t = this._map.getBounds().pad(0.4),
          e = L.rectangle(t, { pmIgnore: !0 }).toGeoJSON(15),
          i = this._snapList.filter((n) => {
            var a, s;
            return (
              (!n.pm ||
                ((s = (a = n.pm) == null ? void 0 : a.options) == null
                  ? void 0
                  : s.allowAutoTracing)) &&
              n instanceof L.Polyline
            );
          }),
          r = [];
        i.forEach((n) => {
          if (!(this._completeIncluded.indexOf(L.stamp(n)) > -1))
            if (t.contains(n.getBounds()))
              r.push(n), this._completeIncluded.push(L.stamp(n));
            else {
              let a = this._intersection(e, n);
              if (!a || a.length === 0) return;
              let s = [];
              L.geoJSON(a)
                .getLayers()
                .forEach((o) => {
                  if (!o || !o.getLatLngs) return;
                  let l = o.getLatLngs(),
                    u = (p) => {
                      L.Util.isArray(p) &&
                        (L.Util.isArray(p[0])
                          ? p.forEach(u)
                          : s.push(L.polyline(p)));
                    };
                  u(l);
                }),
                s.forEach((o) => {
                  var O, I, f, C;
                  let l = n.getLatLngs(),
                    u = o.getLatLngs(),
                    p = [],
                    c;
                  u.flat(999).forEach((M) => {
                    c && (c = M);
                    let T = L.PM.Utils.findDeepCoordIndex(l, M, !1);
                    if (!T.index && T.index !== 0) {
                      let k = L.PM.Utils.findDeepCoordIndex(u, M, !1);
                      p.push({ latlng: M, index: k.index });
                    }
                  }),
                    p.length > 0 &&
                      ((p = p.sort((M, T) => M.index - T.index)),
                      (c = p[0].latlng));
                  let b = L.PM.Utils.findDeepCoordIndex(u, c, !1);
                  if (!b || !b.indexPath) return;
                  let x =
                      b.indexPath.length > 1
                        ? (0, Cu.default)(u, b.parentPath)
                        : u,
                    w = (M) => !!p.find((T) => L.latLng(T.latlng).equals(M)),
                    F = L.polyline([], { color: "green" });
                  for (let M = b.index; M < x.length + b.index; M += 1) {
                    let T = x[(M + x.length) % x.length],
                      k = !0,
                      S = x[(M + 1 + x.length) % x.length];
                    if (w(S)) {
                      let h = w(T);
                      h || (F.addLatLng(T), F.addLatLng(S)),
                        ((I =
                          (O = F.getLatLngs()) == null
                            ? void 0
                            : O.flat(999)) == null
                          ? void 0
                          : I.length) > 1 && r.push(F),
                        (F = L.polyline([], { color: "green" })),
                        h && (k = !1);
                    }
                    k && F.addLatLng(T);
                  }
                  ((C = (f = F.getLatLngs()) == null ? void 0 : f.flat(999)) ==
                  null
                    ? void 0
                    : C.length) > 1 && r.push(F);
                });
            }
        }),
          vu(r, this._map),
          (this._traceList = (this._traceList || []).concat(r));
      },
      _createPathData(t) {
        var i;
        ku(),
          (this._completeIncluded = []),
          (this._traceList = []),
          this._map.getZoom() >= (this.options.autoTraceMaxZoom || 10) &&
            this._addViewportToPathData();
        let e = this._getSegementsOfPoint(L.latLng(t));
        if (
          !e ||
          e.distanceOrgLatLng > (this.options.autoTraceMaxDistance || 20)
        )
          return !1;
        if ((i = e == null ? void 0 : e.closestArray) != null && i.length)
          for (let r of e.closestArray) {
            let n = L.polyline([r[1], t, r[0]]);
            ti(null, null, n, this._map);
          }
        return { clostestData: e };
      },
      _getSegementsOfPoint(t, e, i) {
        t = L.latLng(t);
        let r = e || Xi().graph,
          n;
        if (!r[t.toString()]) {
          let {
            segment: p,
            latlng: c,
            distance: b,
          } = this._calcClosestLayer(t, this._traceList);
          if (!c) return null;
          if (((n = b), (t = L.latLng(c)), !r[t.toString()])) {
            let x = L.polyline([p[1], t.clone(), p[0]]);
            ti(e, i, x, this._map);
          }
        }
        if (!e) {
          let p = Xi();
          (e = p.graph), (i = p.graphData);
        }
        let a = e[t.toString()],
          s = [];
        for (let p in a) {
          let c = L.latLng(i[p]),
            b = e[c.toString()];
          for (let x in b) {
            let w = L.latLng(i[x]),
              F = L.polyline([c, w], { color: "red" });
            s.push(F);
          }
        }
        let o = this._calcClosestLayers(t, s, s.length),
          l,
          u = [];
        for (let p of o)
          (p.distance = Math.floor(p.distance)),
            !l || p.distance < l.distance
              ? ((l = p), (u = [p.layer.getLatLngs()]))
              : p.distance === l.distance && u.push(p.layer.getLatLngs());
        return l
          ? (l.distance === void 0 && (n = l.distance),
            {
              closestArray: u,
              latlng: t,
              distance: l.distance,
              distanceOrgLatLng: n,
            })
          : null;
      },
    },
    Bu = xu;
  function wu(t, e) {
    var i = 0,
      r = 0,
      n = 0,
      a = 0,
      s = 0,
      o = 0,
      l = 0,
      u = 0,
      p = null,
      c = null,
      b = t[0],
      x = t[1],
      w = e.length;
    for (i; i < w; i++) {
      r = 0;
      var F = e[i].length - 1,
        O = e[i];
      if (((p = O[0]), p[0] !== O[F][0] && p[1] !== O[F][1]))
        throw new Error(
          "First and last coordinates in a ring must be the same"
        );
      for (s = p[0] - b, o = p[1] - x, r; r < F; r++) {
        if (
          ((c = O[r + 1]), (u = c[1] - x), (o < 0 && u < 0) || (o > 0 && u > 0))
        ) {
          (p = c), (o = u), (s = p[0] - b);
          continue;
        }
        if (((l = c[0] - t[0]), u > 0 && o <= 0)) {
          if (((a = s * u - l * o), a > 0)) n = n + 1;
          else if (a === 0) return 0;
        } else if (o > 0 && u <= 0) {
          if (((a = s * u - l * o), a < 0)) n = n + 1;
          else if (a === 0) return 0;
        } else if (u === 0 && o < 0) {
          if (((a = s * u - l * o), a === 0)) return 0;
        } else if (o === 0 && u < 0) {
          if (((a = s * u - l * o), a === 0)) return 0;
        } else if (
          o === 0 &&
          u === 0 &&
          ((l <= 0 && s >= 0) || (s <= 0 && l >= 0))
        )
          return 0;
        (p = c), (o = u), (s = l);
      }
    }
    return n % 2 !== 0;
  }
  var Su = wu;
  function qt(t, e, i = {}) {
    let r = { type: "Feature" };
    return (
      (i.id === 0 || i.id) && (r.id = i.id),
      i.bbox && (r.bbox = i.bbox),
      (r.properties = e || {}),
      (r.geometry = t),
      r
    );
  }
  function Tu(t, e, i = {}) {
    if (!t) throw new Error("coordinates is required");
    if (!Array.isArray(t)) throw new Error("coordinates must be an Array");
    if (t.length < 2)
      throw new Error("coordinates must be at least 2 numbers long");
    if (!kn(t[0]) || !kn(t[1]))
      throw new Error("coordinates must contain numbers");
    return qt({ type: "Point", coordinates: t }, e, i);
  }
  function Pu(t, e, i = {}) {
    if (t.length < 2)
      throw new Error("coordinates must be an array of two or more positions");
    return qt({ type: "LineString", coordinates: t }, e, i);
  }
  function Wi(t, e = {}) {
    let i = { type: "FeatureCollection" };
    return (
      e.id && (i.id = e.id), e.bbox && (i.bbox = e.bbox), (i.features = t), i
    );
  }
  function Du(t, e, i = {}) {
    return qt({ type: "MultiLineString", coordinates: t }, e, i);
  }
  function kn(t) {
    return !isNaN(t) && t !== null && !Array.isArray(t);
  }
  function Au(t) {
    if (!t) throw new Error("coord is required");
    if (!Array.isArray(t)) {
      if (
        t.type === "Feature" &&
        t.geometry !== null &&
        t.geometry.type === "Point"
      )
        return [...t.geometry.coordinates];
      if (t.type === "Point") return [...t.coordinates];
    }
    if (
      Array.isArray(t) &&
      t.length >= 2 &&
      !Array.isArray(t[0]) &&
      !Array.isArray(t[1])
    )
      return [...t];
    throw new Error("coord must be GeoJSON Point or an Array of numbers");
  }
  function ei(t) {
    return t.type === "Feature" ? t.geometry : t;
  }
  function re(t, e, i = {}) {
    if (!t) throw new Error("point is required");
    if (!e) throw new Error("polygon is required");
    let r = Au(t),
      n = ei(e),
      a = n.type,
      s = e.bbox,
      o = n.coordinates;
    if (s && Fu(r, s) === !1) return !1;
    a === "Polygon" && (o = [o]);
    let l = !1;
    for (var u = 0; u < o.length; ++u) {
      let p = Su(r, o[u]);
      if (p === 0) return !i.ignoreBoundary;
      p && (l = !0);
    }
    return l;
  }
  function Fu(t, e) {
    return e[0] <= t[0] && e[1] <= t[1] && e[2] >= t[0] && e[3] >= t[1];
  }
  var Ou = re,
    Ru = nn;
  function Qi(t, e, i = {}) {
    let { removeDuplicates: r = !0, ignoreSelfIntersections: n = !1 } = i,
      a = [];
    t.type === "FeatureCollection"
      ? (a = a.concat(t.features))
      : t.type === "Feature"
      ? a.push(t)
      : (t.type === "LineString" ||
          t.type === "Polygon" ||
          t.type === "MultiLineString" ||
          t.type === "MultiPolygon") &&
        a.push(qt(t)),
      e.type === "FeatureCollection"
        ? (a = a.concat(e.features))
        : e.type === "Feature"
        ? a.push(e)
        : (e.type === "LineString" ||
            e.type === "Polygon" ||
            e.type === "MultiLineString" ||
            e.type === "MultiPolygon") &&
          a.push(qt(e));
    let s = Ru(Wi(a), n),
      o = [];
    if (r) {
      let l = {};
      s.forEach((u) => {
        let p = u.join(",");
        l[p] || ((l[p] = !0), o.push(u));
      });
    } else o = s;
    return Wi(o.map((l) => Tu(l)));
  }
  function Iu(t, e) {
    var i,
      r,
      n,
      a,
      s,
      o,
      l,
      u,
      p,
      c,
      b = 0,
      x = t.type === "FeatureCollection",
      w = t.type === "Feature",
      F = x ? t.features.length : 1;
    for (i = 0; i < F; i++) {
      for (
        o = x ? t.features[i].geometry : w ? t.geometry : t,
          u = x ? t.features[i].properties : w ? t.properties : {},
          p = x ? t.features[i].bbox : w ? t.bbox : void 0,
          c = x ? t.features[i].id : w ? t.id : void 0,
          l = o ? o.type === "GeometryCollection" : !1,
          s = l ? o.geometries.length : 1,
          n = 0;
        n < s;
        n++
      ) {
        if (((a = l ? o.geometries[n] : o), a === null)) {
          if (e(null, b, u, p, c) === !1) return !1;
          continue;
        }
        switch (a.type) {
          case "Point":
          case "LineString":
          case "MultiPoint":
          case "Polygon":
          case "MultiLineString":
          case "MultiPolygon": {
            if (e(a, b, u, p, c) === !1) return !1;
            break;
          }
          case "GeometryCollection": {
            for (r = 0; r < a.geometries.length; r++)
              if (e(a.geometries[r], b, u, p, c) === !1) return !1;
            break;
          }
          default:
            throw new Error("Unknown Geometry Type");
        }
      }
      b++;
    }
  }
  function ii(t, e) {
    Iu(t, function (i, r, n, a, s) {
      var o = i === null ? null : i.type;
      switch (o) {
        case null:
        case "Point":
        case "LineString":
        case "Polygon":
          return e(qt(i, n, { bbox: a, id: s }), r, 0) === !1 ? !1 : void 0;
      }
      var l;
      switch (o) {
        case "MultiPoint":
          l = "Point";
          break;
        case "MultiLineString":
          l = "LineString";
          break;
        case "MultiPolygon":
          l = "Polygon";
          break;
      }
      for (var u = 0; u < i.coordinates.length; u++) {
        var p = i.coordinates[u],
          c = { type: l, coordinates: p };
        if (e(qt(c, n), r, u) === !1) return !1;
      }
    });
  }
  function tr(t, e = {}) {
    let i = ei(t);
    switch (
      (!e.properties && t.type === "Feature" && (e.properties = t.properties),
      i.type)
    ) {
      case "Polygon":
        return Gu(i, e);
      case "MultiPolygon":
        return Nu(i, e);
      default:
        throw new Error("invalid poly");
    }
  }
  function Gu(t, e = {}) {
    let i = ei(t).coordinates,
      r = e.properties
        ? e.properties
        : t.type === "Feature"
        ? t.properties
        : {};
    return En(i, r);
  }
  function Nu(t, e = {}) {
    let i = ei(t).coordinates,
      r = e.properties
        ? e.properties
        : t.type === "Feature"
        ? t.properties
        : {},
      n = [];
    return (
      i.forEach((a) => {
        n.push(En(a, r));
      }),
      Wi(n)
    );
  }
  function En(t, e) {
    return t.length > 1 ? Du(t, e) : Pu(t[0], e);
  }
  function ju(t, e, i = {}) {
    var r;
    let n = (r = i.ignoreSelfIntersections) != null ? r : !1,
      a = !0;
    return (
      ii(t, (s) => {
        ii(e, (o) => {
          if (a === !1) return !1;
          a = Uu(s.geometry, o.geometry, n);
        });
      }),
      a
    );
  }
  function Uu(t, e, i) {
    switch (t.type) {
      case "Point":
        switch (e.type) {
          case "Point":
            return !qu(t.coordinates, e.coordinates);
          case "LineString":
            return !xn(e, t);
          case "Polygon":
            return !re(t, e);
        }
        break;
      case "LineString":
        switch (e.type) {
          case "Point":
            return !xn(t, e);
          case "LineString":
            return !zu(t, e, i);
          case "Polygon":
            return !Bn(e, t, i);
        }
        break;
      case "Polygon":
        switch (e.type) {
          case "Point":
            return !re(e, t);
          case "LineString":
            return !Bn(t, e, i);
          case "Polygon":
            return !Vu(e, t, i);
        }
    }
    return !1;
  }
  function xn(t, e) {
    for (let i = 0; i < t.coordinates.length - 1; i++)
      if (Ku(t.coordinates[i], t.coordinates[i + 1], e.coordinates)) return !0;
    return !1;
  }
  function zu(t, e, i) {
    return Qi(t, e, { ignoreSelfIntersections: i }).features.length > 0;
  }
  function Bn(t, e, i) {
    for (let r of e.coordinates) if (re(r, t)) return !0;
    return Qi(e, tr(t), { ignoreSelfIntersections: i }).features.length > 0;
  }
  function Vu(t, e, i) {
    for (let r of t.coordinates[0]) if (re(r, e)) return !0;
    for (let r of e.coordinates[0]) if (re(r, t)) return !0;
    return Qi(tr(t), tr(e), { ignoreSelfIntersections: i }).features.length > 0;
  }
  function Ku(t, e, i) {
    let r = i[0] - t[0],
      n = i[1] - t[1],
      a = e[0] - t[0],
      s = e[1] - t[1];
    return r * s - n * a !== 0
      ? !1
      : Math.abs(a) >= Math.abs(s)
      ? a > 0
        ? t[0] <= i[0] && i[0] <= e[0]
        : e[0] <= i[0] && i[0] <= t[0]
      : s > 0
      ? t[1] <= i[1] && i[1] <= e[1]
      : e[1] <= i[1] && i[1] <= t[1];
  }
  function qu(t, e) {
    return t[0] === e[0] && t[1] === e[1];
  }
  function Hu(t, e, i = {}) {
    var r;
    let n = (r = i.ignoreSelfIntersections) != null ? r : !1,
      a = !1;
    return (
      ii(t, (s) => {
        ii(e, (o) => {
          if (a === !0) return !0;
          a = !ju(s.geometry, o.geometry, { ignoreSelfIntersections: n });
        });
      }),
      a
    );
  }
  var wn = Hu,
    Ju = {
      checkCollision(t, e) {
        let i = this.checkContainedLayer(t, e);
        return (
          !i && !e._pmHasCollision && this._fireContainmentViolation(e, e),
          i &&
            ((i = this.checkIntersectionLayer(t, e)),
            !i && !e._pmHasCollision && this._fireIntersectionViolation(e, e)),
          e instanceof L.LayerGroup
            ? e.eachLayer((r) => {
                this._setColorOfCollisionLayer(r, !i);
              })
            : this._setColorOfCollisionLayer(e, !i),
          (e._pmHasCollision = !i),
          i
        );
      },
      checkContainedLayer(t, e) {
        if (
          this.options.requireContainment &&
          this.options.requireContainment.length > 0
        ) {
          let i = this.options.requireContainment.filter((n) => n);
          if (i.length === 0) return !0;
          let r = this._convertLayerToGeoJSON(t);
          return !!i.find((n) => {
            if (
              n === t ||
              n === e ||
              !n._map ||
              !(
                n instanceof L.Circle ||
                n instanceof L.Polygon ||
                n instanceof L.ImageOverlay
              )
            )
              return !0;
            if (n instanceof L.Polygon)
              return (
                !L.LineUtil.isFlat(n.getLatLngs()) &&
                !L.LineUtil.isFlat(n.getLatLngs()[0])
                  ? n.getLatLngs().map((s) => L.polygon(s))
                  : [n]
              ).find((s) => {
                let o = this._convertLayerToGeoJSON(s),
                  l = yt(o, r) && !zi(o, r);
                return l &&
                  t instanceof L.Polygon &&
                  !L.LineUtil.isFlat(s.getLatLngs()) &&
                  s.getLatLngs().find((u, p) => {
                    if (p === 0) return !1;
                    let c = L.polygon(u).toGeoJSON();
                    return yt(r, c);
                  })
                  ? !1
                  : l;
              });
            let a = this._convertLayerToGeoJSON(n);
            return yt(a, r) && !zi(a, r);
          });
        }
        return !0;
      },
      checkIntersectionLayer(t, e) {
        if (
          this.options.preventIntersection &&
          this.options.preventIntersection.length > 0
        ) {
          let i = this.options.preventIntersection.filter((n) => n);
          if (i.length === 0) return !0;
          let r = this._convertLayerToGeoJSON(t);
          return !i.find((n) => {
            if (n === t || n === e || !n._map) return !1;
            let a = this._convertLayerToGeoJSON(n);
            return wn(a, r, { ignoreSelfIntersections: !0 });
          });
        }
        return !0;
      },
      _convertLayerToGeoJSON(t) {
        let e;
        return (
          t instanceof L.Circle
            ? (e = L.PM.Utils.circleToPolygon(t).toGeoJSON(15))
            : t instanceof L.CircleMarker
            ? (e = t.toGeoJSON(15))
            : t instanceof L.ImageOverlay
            ? (e = L.rectangle(t.getBounds()).toGeoJSON(15))
            : (e = t.toGeoJSON(15)),
          e
        );
      },
      _setColorOfCollisionLayer(t, e) {
        (t instanceof L.Polyline || t instanceof L.CircleMarker) &&
          (e
            ? (t.pmIsRed || (t._pmCachedColor = t.options.color),
              t.setStyle({ color: "#f00000ff" }),
              (t.pmIsRed = !0))
            : t.pmIsRed &&
              (t.setStyle({ color: t._pmCachedColor }), (t.pmIsRed = !1)));
      },
      _isCollisionActive() {
        return (
          (this.options.requireContainment &&
            this.options.requireContainment.length > 0) ||
          (this.options.preventIntersection &&
            this.options.preventIntersection.length > 0)
        );
      },
    },
    Sn = Ju,
    $u = L.Class.extend({
      includes: [yn, Qe, Yi, Bu, Sn],
      options: {
        snappable: !0,
        snapDistance: 20,
        snapMiddle: !1,
        allowSelfIntersection: !0,
        tooltips: !0,
        templineStyle: {},
        hintlineStyle: { color: "#3388ff", dashArray: "5,5" },
        pathOptions: null,
        cursorMarker: !0,
        finishOn: null,
        markerStyle: { draggable: !0, icon: L.icon() },
        hideMiddleMarkers: !1,
        minRadiusCircle: null,
        maxRadiusCircle: null,
        minRadiusCircleMarker: null,
        maxRadiusCircleMarker: null,
        resizeableCircleMarker: !1,
        resizableCircle: !0,
        markerEditable: !0,
        continueDrawing: !1,
        snapSegment: !0,
        requireSnapToFinish: !1,
        rectangleAngle: 0,
        allowCircleCut: !0,
        cutAsCircle: !0,
        closedPolygonEdge: !1,
        closedPolygonFill: !1,
        autoTracing: !1,
        autoTraceMaxZoom: 10,
        autoTraceUpdateOnMouseMove: !1,
        autoTraceMaxDistance: 20,
        snapGuidesStyle: { color: "red", dashArray: [2, 5], weight: 2 },
        snapGuidesAngles: [90],
        showSnapGuides: !1,
        textOptions: {
          text: null,
          focusAfterDraw: null,
          removeIfEmpty: null,
          className: null,
          textMarkerCentered: null,
        },
        freehandOptions: { fill: !1 },
        lassoDrawOptions: {},
        customShapeGeoJSONOptions: {},
        requireContainment: null,
      },
      setOptions(t) {
        L.Util.setOptions(this, t), this.setStyle(this.options);
      },
      setStyle() {},
      getOptions() {
        return this.options;
      },
      initialize(t) {
        let e = new L.Icon.Default();
        (e.options.tooltipAnchor = [0, 0]),
          (this.options.markerStyle.icon = e),
          (this._map = t),
          (this.shapes = [
            "Marker",
            "CircleMarker",
            "Line",
            "Polygon",
            "Rectangle",
            "Circle",
            "Cut",
            "Text",
            "Split",
            "CutCircle",
            "Freehand",
            "Lasso",
            "CustomShape",
          ]),
          this.shapes.forEach((i) => {
            this[i] = new L.PM.Draw[i](this._map);
          }),
          this.Marker.setOptions({ continueDrawing: !0 }),
          this.CircleMarker.setOptions({ continueDrawing: !0 });
      },
      setPathOptions(t, e = !1) {
        e
          ? (this.options.pathOptions = (0, _u.default)(
              this.options.pathOptions,
              t
            ))
          : (this.options.pathOptions = t);
      },
      getShapes() {
        return this.shapes;
      },
      getShape() {
        return this._shape;
      },
      enable(t, e) {
        if (!t)
          throw new Error(
            `Error: Please pass a shape as a parameter. Possible shapes are: ${this.getShapes().join(
              ","
            )}`
          );
        this.disable(), this[t].enable(e);
      },
      disable() {
        this.shapes.forEach((t) => {
          this[t].disable();
        });
      },
      addControls() {
        this.shapes.forEach((t) => {
          this[t].addButton();
        });
      },
      getActiveShape() {
        let t;
        return (
          this.shapes.forEach((e) => {
            this[e]._enabled && (t = e);
          }),
          t
        );
      },
      _setGlobalDrawMode() {
        this._shape === "Cut" || this._shape === "CutCircle"
          ? this._fireGlobalCutModeToggled()
          : this._shape === "Split"
          ? this._fireGlobalSplitModeToggled()
          : this._shape === "Lasso"
          ? this._fireGlobalLassoModeToggled()
          : this._fireGlobalDrawModeToggled();
        let t = [];
        this._map.eachLayer((e) => {
          (e instanceof L.Polyline ||
            e instanceof L.Marker ||
            e instanceof L.Circle ||
            e instanceof L.CircleMarker ||
            e instanceof L.ImageOverlay) &&
            (e._pmTempLayer || t.push(e));
        }),
          this._enabled
            ? t.forEach((e) => {
                L.PM.Utils.disablePopup(e);
              })
            : t.forEach((e) => {
                L.PM.Utils.enablePopup(e);
              });
      },
      createNewDrawInstance(t, e) {
        let i = this._getShapeFromBtnName(e);
        if (this[t]) throw new TypeError("Draw Type already exists");
        if (!L.PM.Draw[i])
          throw new TypeError(`There is no class L.PM.Draw.${i}`);
        return (
          (this[t] = new L.PM.Draw[i](this._map)),
          (this[t].toolbarButtonName = t),
          (this[t]._shape = t),
          this.shapes.push(t),
          this[e] && this[t].setOptions(this[e].options),
          this[t].setOptions(this[t].options),
          this[t]
        );
      },
      _getShapeFromBtnName(t) {
        let e = {
          drawMarker: "Marker",
          drawCircle: "Circle",
          drawPolygon: "Polygon",
          drawPolyline: "Line",
          drawRectangle: "Rectangle",
          drawCircleMarker: "CircleMarker",
          editMode: "Edit",
          dragMode: "Drag",
          cutPolygon: "Cut",
          removalMode: "Removal",
          rotateMode: "Rotate",
          drawText: "Text",
          scaleMode: "Scale",
          snappingOption: "Snap",
          pinningOption: "Pin",
          splitMode: "Split",
          autoTracingOption: "AutoTrace",
          cutCircle: "CutCircle",
          snapGuidesOption: "SnapGuides",
          copyLayerMode: "CopyLayer",
        };
        return e[t] ? e[t] : this[t] ? this[t]._shape : t;
      },
      _finishLayer(t) {
        t.pm &&
          (t.pm.setOptions(this.options),
          (t.pm._shape = this._shape),
          (t.pm._map = this._map)),
          this._addDrawnLayerProp(t);
      },
      _addDrawnLayerProp(t) {
        t._drawnByGeoman = !0;
      },
      _setPane(t, e) {
        e === "layerPane"
          ? (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.layerPane) ||
              "overlayPane")
          : e === "vertexPane"
          ? (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.vertexPane) ||
              "markerPane")
          : e === "markerPane" &&
            (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.markerPane) ||
              "markerPane");
      },
      _isFirstLayer() {
        return (
          (this._map || this._layer._map).pm.getGeomanLayers().length === 0
        );
      },
    }),
    $ = $u;
  $.Marker = $.extend({
    initialize(t) {
      (this._map = t),
        (this._shape = "Marker"),
        (this.toolbarButtonName = "drawMarker");
    },
    enable(t) {
      L.Util.setOptions(this, t),
        this.initMeasurement(),
        (this._enabled = !0),
        this._map.getContainer().classList.add("geoman-draw-cursor"),
        this._map.on("click", this._createMarker, this),
        this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
        (this._hintMarker = L.marker(
          this._map.getCenter(),
          this.options.markerStyle
        )),
        this._setPane(this._hintMarker, "markerPane"),
        (this._hintMarker._pmTempLayer = !0),
        this._hintMarker.addTo(this._map),
        this.options.tooltips &&
          this._hintMarker
            .bindTooltip(N("tooltips.placeMarker"), {
              permanent: !0,
              offset: L.point(0, 10),
              direction: "bottom",
              opacity: 0.8,
            })
            .openTooltip(),
        (this._layer = this._hintMarker),
        this._map.on("mousemove", this._syncHintMarker, this),
        this.options.markerEditable &&
          this._map.eachLayer((e) => {
            this.isRelevantMarker(e) && e.pm.enable();
          }),
        this._fireDrawStart(),
        this._setGlobalDrawMode();
    },
    disable() {
      this._enabled &&
        ((this._enabled = !1),
        this._map.getContainer().classList.remove("geoman-draw-cursor"),
        this._map.off("click", this._createMarker, this),
        this._hintMarker.remove(),
        this._map.off("mousemove", this._syncHintMarker, this),
        this._map.eachLayer((t) => {
          this.isRelevantMarker(t) && t.pm.disable();
        }),
        this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
        this.options.snappable && this._cleanupSnapping(),
        this._fireDrawEnd(),
        this._setGlobalDrawMode());
    },
    enabled() {
      return this._enabled;
    },
    toggle(t) {
      this.enabled() ? this.disable() : this.enable(t);
    },
    isRelevantMarker(t) {
      return (
        t instanceof L.Marker &&
        t.pm &&
        !t._pmTempLayer &&
        !t.pm._initTextMarker
      );
    },
    _syncHintMarker(t) {
      if ((this._hintMarker.setLatLng(t.latlng), this.options.snappable)) {
        let r = t;
        (r.target = this._hintMarker), this._handleSnapping(r);
      }
      this._calcMeasurement(this._hintMarker);
      let e = N("tooltips.placeMarker"),
        i = this.showMeasurementTooltip(this._hintMarker, this._hintMarker);
      this.unbindTooltips(),
        this._hintMarker.unbindTooltip(),
        this.setTooltip(e + i, this._hintMarker),
        this._fireChange(this._hintMarker.getLatLng(), "Draw");
    },
    _createMarker(t) {
      if (
        !t.latlng ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer()) ||
        (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
        !this.checkCollision(this._hintMarker, this._hintMarker))
      )
        return;
      let e = this._hintMarker.getLatLng(),
        i = new L.Marker(e, this.options.markerStyle);
      this._setPane(i, "markerPane"),
        this._finishLayer(i),
        this.addMeasurementTooltipToLayer(i),
        i.pm || (i.options.draggable = !1),
        i.addTo(this._map.pm._getContainingLayer()),
        i.pm && this.options.markerEditable
          ? i.pm.enable()
          : i.dragging && i.dragging.disable(),
        this._fireCreate(i),
        this._cleanupSnapping(),
        this.options.continueDrawing || this.disable(),
        this._calcMeasurement(this._hintMarker);
      let r = N("tooltips.placeMarker"),
        n = this.showMeasurementTooltip(this._hintMarker, this._hintMarker);
      this.unbindTooltips(),
        this._hintMarker.unbindTooltip(),
        this.setTooltip(r + n, this._hintMarker);
    },
    setStyle() {
      var t, e;
      (t = this.options.markerStyle) != null &&
        t.icon &&
        ((e = this._hintMarker) == null ||
          e.setIcon(this.options.markerStyle.icon));
    },
  });
  var Zu = Q(vt());
  function Tn(t, e, i) {
    let r = e.x - t.x;
    if (r === 0) return [i, e.x];
    let n = (e.y - t.y) / r,
      a = t.y + (i - t.x) * n;
    return L.point([i, a]);
  }
  function er(t, e, i, r) {
    let [n, a, s, o] = [t.x, t.y, e.x, e.y],
      [l, u, p, c] = [i.x, i.y, r.x, r.y],
      b = (c - u) * (s - n) - (p - l) * (o - a);
    if (!b) return null;
    let x = ((p - l) * (a - u) - (c - u) * (n - l)) / b,
      w = ((s - n) * (a - u) - (o - a) * (n - l)) / b;
    return {
      x: n + x * (s - n),
      y: a + x * (o - a),
      seg1: x >= 0 && x <= 1,
      seg2: w >= 0 && w <= 1,
    };
  }
  function ne(t, e) {
    return e.project(t);
  }
  function Ee(t, e) {
    return e.unproject(L.point(t));
  }
  function Yu(t, e, i) {
    let r = (Math.PI / 180) * e,
      n = t.x + i * Math.cos(r),
      a = t.y + i * Math.sin(r);
    return L.point([n, a]);
  }
  var Xu = {
      _initSnapGuides(t) {
        this._cleanupSnapGuides(),
          (this._snapGuidesGroup = new L.FeatureGroup()),
          (this._snapGuidesGroup._pmTempLayer = !0),
          this._snapGuidesGroup.addTo(t);
      },
      _cleanupSnapGuides() {
        this._snapGuidesGroup &&
          (this._snapGuidesGroup.clearLayers(), (this._snapGuidesData = []));
      },
      _addSnapGuidesWhileDrawing() {
        if ((this._cleanupSnapGuides(), !this.options.showSnapGuides)) return;
        let t = this._layer.getLatLngs();
        if (t.length === 1) {
          let e = t[0],
            i = L.latLng(e).clone();
          this._createSnapGuidesLines(e, i);
        } else if (t.length > 1) {
          let e = t[0],
            i = t[1];
          this._createSnapGuidesLines(e, i);
          let r = t[t.length - 2],
            n = t[t.length - 1];
          this._createSnapGuidesLines(n, r);
        }
        this._findSnapGuidesIntersectionPoints();
      },
      _addSnapGuidesWhileEditing(t, e, i, r) {
        if ((this._cleanupSnapGuides(), !this.options.showSnapGuides)) return;
        let n =
            e.length > 1 ? (0, Zu.default)(this._markers, r) : this._markers,
          a = (i + 1) % n.length,
          s = (i + (n.length - 1)) % n.length,
          o = t.getLatLng(),
          l = n[s].getLatLng(),
          u = n[a].getLatLng();
        this._createSnapGuidesLines(l, o),
          this._createSnapGuidesLines(u, o),
          this._findSnapGuidesIntersectionPoints();
      },
      _createSnapGuidesLines(t, e) {
        let i = this.options.snapGuidesAngles || [90],
          r = [];
        if (i.length > 0) {
          let n = new Set();
          i.forEach((a) => {
            if (a > 0)
              for (let s = 0; s < Math.floor(360 / a) / 2; s += 1) n.add(s * a);
          }),
            n.forEach((a) => {
              r = r.concat(this._createSnapGuidesLineByAngle(t, e, a));
            });
        }
        r.forEach((n) => {
          new L.Polyline(n.latlngs, {
            ...this.options.snapGuidesStyle,
            pmIgnore: !0,
            snapIgnore: !1,
          }).addTo(this._snapGuidesGroup);
        }),
          (this._snapGuidesData = this._snapGuidesData.concat([r]));
      },
      _createSnapGuidesLineByAngle(t, e, i) {
        let r = ne([t.lat, t.lng], this._map),
          n = ne([e.lat, e.lng], this._map),
          a = (Math.atan2(n.y - r.y, n.x - r.x) * 180) / Math.PI + 90;
        (a += a < 0 ? 360 : 0), (i += a), (i %= 360);
        let s = ne([90, t.lng - 360], this._map),
          o = ne([90, t.lng + 360], this._map),
          l = ne([-90, t.lng - 360], this._map),
          u = ne([-90, t.lng + 360], this._map),
          p,
          c,
          b,
          x;
        if (i % 180 === 0) (b = L.point([r.x, s.y])), (x = L.point([r.x, l.y]));
        else if (i % 90 === 0)
          (b = L.point([s.x, r.y])), (x = L.point([u.x, r.y]));
        else {
          let w = Yu(r, i + 90, 1e4);
          (p = Tn(r, w, s.y)),
            (c = Tn(r, w, l.y)),
            (b = er(r, p, s, o)),
            (x = er(r, c, l, u));
        }
        return [
          { latlngs: [Ee(r, this._map), Ee(b, this._map)], points: [r, b] },
          { latlngs: [Ee(r, this._map), Ee(x, this._map)], points: [r, x] },
        ];
      },
      _findSnapGuidesIntersectionPoints() {
        let t = {};
        this._snapGuidesData.forEach((e) => {
          e.forEach((i) => {
            let r = L.stamp(i);
            (t[r] = t[r] || []),
              this._snapGuidesData.forEach((n) => {
                n !== e &&
                  n.forEach((a) => {
                    let s = L.stamp(a);
                    if (t[r].indexOf(s) > -1) return;
                    t[r].push(s), (t[s] = t[s] || []), t[s].push(r);
                    let o = er(
                      i.points[0],
                      i.points[1],
                      a.points[0],
                      a.points[1]
                    );
                    o != null &&
                      o.x &&
                      o.y &&
                      o.seg1 &&
                      o.seg2 &&
                      L.marker(Ee(o, this._map), { opacity: 0 }).addTo(
                        this._snapGuidesGroup
                      );
                  });
              });
          });
        });
      },
    },
    ri = Xu;
  ($.Line = $.extend({
    includes: [ri],
    initialize(t) {
      (this._map = t),
        (this._shape = "Line"),
        (this.toolbarButtonName = "drawPolyline"),
        (this._doesSelfIntersect = !1);
    },
    enable(t) {
      L.Util.setOptions(this, t),
        this.initMeasurement(),
        (this._enabled = !0),
        (this._markers = []),
        (this._layerGroup = new L.FeatureGroup()),
        (this._layerGroup._pmTempLayer = !0),
        this._layerGroup.addTo(this._map),
        (this._layer = L.polyline([], {
          ...this.options.templineStyle,
          pmIgnore: !1,
        })),
        this._setPane(this._layer, "layerPane"),
        (this._layer._pmTempLayer = !0),
        this._layerGroup.addLayer(this._layer),
        (this._hintline = L.polyline([], this.options.hintlineStyle)),
        this._setPane(this._hintline, "layerPane"),
        (this._hintline._pmTempLayer = !0),
        this._layerGroup.addLayer(this._hintline),
        (this._hintMarker = L.marker(this._map.getCenter(), {
          interactive: !1,
          zIndexOffset: 100,
          icon: L.divIcon({ className: "marker-icon cursor-marker" }),
        })),
        this._setPane(this._hintMarker, "vertexPane"),
        (this._hintMarker._pmTempLayer = !0),
        this._layerGroup.addLayer(this._hintMarker),
        this.options.cursorMarker &&
          L.DomUtil.addClass(this._hintMarker._icon, "visible"),
        this.options.tooltips &&
          this._hintMarker
            .bindTooltip(N("tooltips.firstVertex"), {
              permanent: !0,
              offset: L.point(0, 10),
              direction: "bottom",
              opacity: 0.8,
            })
            .openTooltip(),
        this._map.getContainer().classList.add("geoman-draw-cursor"),
        this._map.on("click", this._createVertex, this),
        this.options.finishOn &&
          this.options.finishOn !== "snap" &&
          this._map.on(this.options.finishOn, this._finishShape, this),
        this.options.finishOn === "dblclick" &&
          ((this.tempMapDoubleClickZoomState =
            this._map.doubleClickZoom._enabled),
          this.tempMapDoubleClickZoomState &&
            this._map.doubleClickZoom.disable()),
        this._map.on("mousemove", this._syncHintMarker, this),
        this._hintMarker.on("move", this._syncHintLine, this),
        this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
        (this._otherSnapLayers = []),
        (this.isRed = !1),
        this._initSnapGuides(this._layerGroup),
        this._fireDrawStart(),
        this._setGlobalDrawMode();
    },
    disable() {
      this._enabled &&
        ((this._enabled = !1),
        this._map.getContainer().classList.remove("geoman-draw-cursor"),
        this._map.off("click", this._createVertex, this),
        this._map.off("mousemove", this._syncHintMarker, this),
        this.options.finishOn &&
          this.options.finishOn !== "snap" &&
          this._map.off(this.options.finishOn, this._finishShape, this),
        this.tempMapDoubleClickZoomState && this._map.doubleClickZoom.enable(),
        this._map.removeLayer(this._layerGroup),
        this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
        this.options.snappable && this._cleanupSnapping(),
        this._disableAutoTracing(),
        this._fireDrawEnd(),
        this._setGlobalDrawMode());
    },
    enabled() {
      return this._enabled;
    },
    toggle(t) {
      this.enabled() ? this.disable() : this.enable(t);
    },
    _syncHintLine() {
      if (this.options.autoTracing && this.options.autoTraceUpdateOnMouseMove)
        this._autoTraceEnabled ||
          this._enableAutoTracing(this._hintMarker.getLatLng()),
          this._autoTraceMouseMove(this._hintMarker.getLatLng());
      else {
        let t = this._layer.getLatLngs();
        if (t.length > 0) {
          let e = t[t.length - 1];
          this._hintline.setLatLngs([e, this._hintMarker.getLatLng()]);
          let i = this.checkCollision(this._hintline, this._layer);
          this._setColorOfCollisionLayer(this._hintline, !i);
        }
      }
    },
    _syncHintMarker(t) {
      if ((this._hintMarker.setLatLng(t.latlng), this.options.snappable)) {
        let r = t;
        (r.target = this._hintMarker), this._handleSnapping(r);
      }
      let e =
        this._layer.pm._shape === "Line"
          ? L.polyline(this._layer.getLatLngs())
          : L.polygon(this._layer.getLatLngs());
      e.addLatLng(this._hintMarker.getLatLng()),
        (this._layer.pm.measurements = this._calcMeasurement(e)),
        e.getLatLngs().flat().length > 1 &&
          this.showMeasurementTooltip(this._layer, this._hintMarker),
        this.options.allowSelfIntersection ||
          this._handleSelfIntersection(!0, this._hintMarker.getLatLng());
      let i = this._layer._defaultShape().slice();
      i.push(this._hintMarker.getLatLng()), this._change(i);
    },
    hasSelfIntersection() {
      return ke(this._layer.toGeoJSON(15)).features.length > 0;
    },
    _handleSelfIntersection(t, e) {
      let i = L.polyline(this._layer.getLatLngs());
      t && (e || (e = this._hintMarker.getLatLng()), i.addLatLng(e));
      let r = ke(i.toGeoJSON(15));
      (this._doesSelfIntersect = r.features.length > 0),
        this._doesSelfIntersect
          ? this.isRed ||
            ((this.isRed = !0),
            this._hintline.setStyle({ color: "#f00000ff" }),
            this._fireIntersect(r, this._map, "Draw"))
          : this._hintline.isEmpty() ||
            ((this.isRed = !1),
            this._hintline.setStyle(this.options.hintlineStyle));
    },
    _createVertex(t) {
      if (
        (!this.options.allowSelfIntersection &&
          (this._handleSelfIntersection(!0, t.latlng),
          this._doesSelfIntersect)) ||
        (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
        !this.checkCollision(this._hintMarker, this._layer))
      )
        return;
      let e = this._hintMarker.getLatLng();
      if (this._layer.getLatLngs().length > 0) {
        let o = L.PM.Utils.copyLayer(this._layer);
        if ((o.addLatLng(e), !this.checkCollision(o, this._layer))) return;
      }
      let i = !1;
      if (
        !this._autoTraceEnabled &&
        this.options.autoTracing &&
        (this._enableAutoTracing(e),
        this._autoTraceEnabled &&
          ((e = this._hintMarker.getLatLng()),
          this._layer.getLatLngs().length > 0))
      ) {
        let o = this._markers[this._markers.length - 1];
        this._createPathData(o.getLatLng());
      }
      this._autoTraceEnabled &&
        this.options.autoTracing &&
        ((this._lastMouseLatLng = e), (i = !!this._autoTraceCalculatePath(!0)));
      let r = this._layer.getLatLngs(),
        n = r[r.length - 1],
        a;
      if (
        (i &&
          this._getAutoTraceCoords().length > 0 &&
          ((this._autoTraceTempCoords.length === 0 &&
            !this._autoTraceCurrentSnapLatLng) ||
            ((a = this._autoTraceCurrentSnapLatLng),
            this._addAutoTraceLatLngs(),
            (r = this._layer.getLatLngs()),
            a && (e = a))),
        e.equals(r[0]) ||
          (r.length > 0 &&
            e.equals(n) &&
            this._autoTraceCurrentSnapLatLng !== this._hintMarker.getLatLng()))
      ) {
        this._finishShape();
        return;
      }
      (this._layer._latlngInfo = this._layer._latlngInfo || []),
        this._layer._latlngInfo.push({
          latlng: e,
          snapInfo: this._hintMarker._snapInfo,
        }),
        this._layer.addLatLng(e);
      let s = this._createMarker(e);
      this._setTooltipText(),
        this._setHintLineAfterNewVertex(e),
        this._addSnapGuidesWhileDrawing(),
        this._calcMeasurement(this._layer),
        this.showMeasurementTooltip(this._layer, this._hintMarker),
        this._fireVertexAdded(s, void 0, e, "Draw"),
        this._change(this._layer.getLatLngs()),
        this.options.finishOn === "snap" &&
          this._hintMarker._snapped &&
          this._finishShape(t);
    },
    _setHintLineAfterNewVertex(t) {
      this._hintline.setLatLngs([t, t]);
    },
    _removeLastVertex() {
      let t = this._markers;
      if (t.length <= 1) {
        this.disable();
        return;
      }
      let e = this._layer.getLatLngs(),
        i = t[t.length - 1],
        { indexPath: r } = L.PM.Utils.findDeepMarkerIndex(t, i);
      t.pop(), this._layerGroup.removeLayer(i);
      let n = t[t.length - 1],
        a = e.indexOf(n.getLatLng());
      (e = e.slice(0, a + 1)),
        this._removeAutoTraceLatLng(i.getLatLng(), n.getLatLng()),
        this._layer.setLatLngs(e),
        this._layer._latlngInfo.pop(),
        this._addSnapGuidesWhileDrawing(),
        this._calcMeasurement(this._layer),
        this.showMeasurementTooltip(this._layer, this._hintMarker),
        this._syncHintLine(),
        this._setTooltipText(),
        this.checkCollision(this._hintMarker, this._layer),
        this._fireVertexRemoved(i, r, "Draw"),
        this._change(this._layer.getLatLngs());
    },
    _finishShape() {
      if (
        (!this.options.allowSelfIntersection &&
          (this._handleSelfIntersection(!1), this._doesSelfIntersect)) ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer()) ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer()) ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer()) ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer()) ||
        (this.options.requireSnapToFinish &&
          !this._hintMarker._snapped &&
          !this._isFirstLayer())
      )
        return;
      let t = this._layer.getLatLngs();
      if (t.length <= 1) return;
      let e = L.polyline(t, this.options.pathOptions);
      this._setPane(e, "layerPane"),
        this._finishLayer(e),
        e.addTo(this._map.pm._getContainingLayer()),
        this.addMeasurementTooltipToLayer(e),
        this._fireCreate(e),
        this.options.snappable && this._cleanupSnapping(),
        this._disableAutoTracing(),
        this.disable(),
        this.options.continueDrawing && this.enable();
    },
    _createMarker(t) {
      let e = new L.Marker(t, {
        draggable: !1,
        icon: L.divIcon({ className: "marker-icon" }),
      });
      return (
        this._setPane(e, "vertexPane"),
        (e._pmTempLayer = !0),
        this._layerGroup.addLayer(e),
        this._markers.push(e),
        e.on("click", this._finishShape, this),
        e
      );
    },
    _setTooltipText() {
      let { length: t } = this._layer.getLatLngs().flat(),
        e = "";
      t <= 1
        ? (e = N("tooltips.continueLine"))
        : (e = N("tooltips.finishLine")),
        this._hintMarker.setTooltipContent(e);
    },
    _change(t) {
      this._fireChange(t, "Draw");
    },
    setStyle() {
      var t, e;
      (t = this._layer) == null || t.setStyle(this.options.templineStyle),
        (e = this._hintline) == null || e.setStyle(this.options.hintlineStyle);
    },
  })),
    ($.Polygon = $.Line.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "Polygon"),
          (this.toolbarButtonName = "drawPolygon");
      },
      enable(t) {
        if (
          (L.PM.Draw.Line.prototype.enable.call(this, t),
          (this._layer.pm._shape = "Polygon"),
          this.options.closedPolygonFill &&
            ((this._polygonFill = L.polygon([], {
              ...this.options.templineStyle,
              stroke: !1,
              pmIgnore: !0,
            })),
            this._setPane(this._polygonFill, "layerPane"),
            (this._hintline._pmTempLayer = !0),
            this._layerGroup.addLayer(this._polygonFill),
            this._polygonFill.bringToBack()),
          this.options.closedPolygonEdge)
        ) {
          let e = this.options.hintlineStyle.opacity || 1;
          (e = e - 0.4 > 0 ? e - 0.4 : e),
            (this._hintlineClosing = L.polyline([], {
              ...this.options.hintlineStyle,
              opacity: e,
            })),
            this._setPane(this._hintline, "layerPane"),
            (this._hintlineClosing._pmTempLayer = !0),
            this._layerGroup.addLayer(this._hintlineClosing);
        }
      },
      disable() {
        L.PM.Draw.Line.prototype.disable.call(this),
          (this._polygonFill = void 0);
      },
      _syncHintLine() {
        if (this.options.autoTracing && this.options.autoTraceUpdateOnMouseMove)
          this._autoTraceEnabled ||
            this._enableAutoTracing(this._hintMarker.getLatLng()),
            this._autoTraceMouseMove(this._hintMarker.getLatLng());
        else {
          let t = this._layer.getLatLngs();
          if (t.length > 0) {
            let e = [t[t.length - 1], this._hintMarker.getLatLng()];
            this._hintline.setLatLngs(e);
            let i = this.checkCollision(this._hintline, this._layer);
            this.options.closedPolygonEdge &&
              t.length > 1 &&
              (this._hintlineClosing.setLatLngs([
                this._hintMarker.getLatLng(),
                t[0],
              ]),
              (i =
                i && this.checkCollision(this._hintlineClosing, this._layer))),
              this.options.closedPolygonFill &&
                this._polygonFill &&
                (this._polygonFill.setLatLngs([
                  ...t,
                  this._hintMarker.getLatLng(),
                ]),
                (i = i && this.checkCollision(this._polygonFill, this._layer))),
              this._setColorOfCollisionLayer(this._layer, !i),
              this._setColorOfCollisionLayer(this._hintline, !i),
              this._hintlineClosing &&
                this._setColorOfCollisionLayer(this._hintlineClosing, !i),
              this._polygonFill &&
                this._setColorOfCollisionLayer(this._polygonFill, !i);
          }
        }
      },
      _setHintLineAfterNewVertex(t) {
        let e = this._layer.getLatLngs();
        e.length > 2 &&
        this.options.closedPolygonEdge &&
        (!this._autoTraceEnabled || !this.options.autoTracing)
          ? this._hintlineClosing.setLatLngs([t, e[0]])
          : this._hintline.setLatLngs([t, t]);
      },
      _createMarker(t) {
        let e = new L.Marker(t, {
          draggable: !1,
          icon: L.divIcon({ className: "marker-icon" }),
        });
        return (
          this._setPane(e, "vertexPane"),
          (e._pmTempLayer = !0),
          this._layerGroup.addLayer(e),
          this._markers.push(e),
          this._layer.getLatLngs().flat().length === 1
            ? (e.on("click", this._finishShape, this),
              (this._tempSnapLayerIndex = this._otherSnapLayers.push(e) - 1),
              this.options.snappable && this._cleanupSnapping())
            : e.on("click", () => 1),
          e
        );
      },
      _setTooltipText() {
        let { length: t } = this._layer.getLatLngs().flat(),
          e = "";
        t <= 2
          ? (e = N("tooltips.continueLine"))
          : (e = N("tooltips.finishPoly")),
          this._hintMarker.setTooltipContent(e);
      },
      _finishShape() {
        if (
          (!this.options.allowSelfIntersection &&
            (this._handleSelfIntersection(!0, this._layer.getLatLngs()[0]),
            this._doesSelfIntersect)) ||
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer())
        )
          return;
        let t = L.polygon(this._layer.getLatLngs(), this.options.pathOptions);
        if (!this.checkCollision(t, this._layer)) return;
        if (
          this._autoTraceEnabled &&
          this.options.autoTracing &&
          ((this._lastMouseLatLng = this._layer.getLatLngs()[0]),
          this._autoTraceCalculatePath(!0),
          this._autoTraceTempCoords.length > 0)
        ) {
          let i = this._autoTraceCurrentSnapLatLng;
          this._addAutoTraceLatLngs(!0),
            i &&
              this._layer.getLatLngs()[this._layer.getLatLngs().length - 1] !==
                i &&
              this._layer.addLatLng(i);
        }
        let e = this._layer.getLatLngs();
        e.length <= 2 ||
          (t.setLatLngs(e),
          this._setPane(t, "layerPane"),
          this._finishLayer(t),
          t.addTo(this._map.pm._getContainingLayer()),
          this.addMeasurementTooltipToLayer(t),
          this._fireCreate(t),
          this._cleanupSnapping(),
          this._disableAutoTracing(),
          this._otherSnapLayers.splice(this._tempSnapLayerIndex, 1),
          delete this._tempSnapLayerIndex,
          this.disable(),
          this.options.continueDrawing && this.enable());
      },
    })),
    ($.Rectangle = $.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "Rectangle"),
          (this.toolbarButtonName = "drawRectangle");
      },
      enable(t) {
        if (
          (L.Util.setOptions(this, t),
          this.initMeasurement(),
          (this._enabled = !0),
          (this._layerGroup = new L.FeatureGroup()),
          (this._layerGroup._pmTempLayer = !0),
          this._layerGroup.addTo(this._map),
          (this._layer = L.rectangle(
            [
              [0, 0],
              [0, 0],
            ],
            this.options.pathOptions
          )),
          this._setPane(this._layer, "layerPane"),
          (this._layer._pmTempLayer = !0),
          (this._startMarker = L.marker(this._map.getCenter(), {
            icon: L.divIcon({ className: "marker-icon rect-start-marker" }),
            draggable: !1,
            zIndexOffset: -100,
            opacity: this.options.cursorMarker ? 1 : 0,
          })),
          this._setPane(this._startMarker, "vertexPane"),
          (this._startMarker._pmTempLayer = !0),
          this._layerGroup.addLayer(this._startMarker),
          (this._hintMarker = L.marker(this._map.getCenter(), {
            zIndexOffset: 150,
            icon: L.divIcon({ className: "marker-icon cursor-marker" }),
          })),
          this._setPane(this._hintMarker, "vertexPane"),
          (this._hintMarker._pmTempLayer = !0),
          this._layerGroup.addLayer(this._hintMarker),
          this.options.cursorMarker &&
            L.DomUtil.addClass(this._hintMarker._icon, "visible"),
          this.options.tooltips &&
            this._hintMarker
              .bindTooltip(N("tooltips.firstVertex"), {
                permanent: !0,
                offset: L.point(0, 10),
                direction: "bottom",
                opacity: 0.8,
              })
              .openTooltip(),
          this.options.cursorMarker)
        ) {
          this._styleMarkers = [];
          for (let e = 0; e < 2; e += 1) {
            let i = L.marker(this._map.getCenter(), {
              icon: L.divIcon({ className: "marker-icon rect-style-marker" }),
              draggable: !1,
              zIndexOffset: 100,
            });
            this._setPane(i, "vertexPane"),
              (i._pmTempLayer = !0),
              this._layerGroup.addLayer(i),
              this._styleMarkers.push(i);
          }
        }
        this._map.getContainer().classList.add("geoman-draw-cursor"),
          this._map.on("click", this._placeStartingMarkers, this),
          this._map.on("mousemove", this._syncHintMarker, this),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
          (this._otherSnapLayers = []),
          this._fireDrawStart(),
          this._setGlobalDrawMode();
      },
      disable() {
        this._enabled &&
          ((this._enabled = !1),
          this._map.getContainer().classList.remove("geoman-draw-cursor"),
          this._map.off("click", this._finishShape, this),
          this._map.off("click", this._placeStartingMarkers, this),
          this._map.off("mousemove", this._syncHintMarker, this),
          this._map.removeLayer(this._layerGroup),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
          this.options.snappable && this._cleanupSnapping(),
          this._fireDrawEnd(),
          this._setGlobalDrawMode());
      },
      enabled() {
        return this._enabled;
      },
      toggle(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      _placeStartingMarkers(t) {
        if (
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          !this.checkCollision(this._hintMarker, this._layer))
        )
          return;
        let e = this._hintMarker.getLatLng();
        L.DomUtil.addClass(this._startMarker._icon, "visible"),
          this._startMarker.setLatLng(e),
          this.options.cursorMarker &&
            this._styleMarkers &&
            this._styleMarkers.forEach((i) => {
              L.DomUtil.addClass(i._icon, "visible"), i.setLatLng(e);
            }),
          this._map.off("click", this._placeStartingMarkers, this),
          this._map.on("click", this._finishShape, this),
          this._hintMarker.setTooltipContent(N("tooltips.finishRect")),
          this._setRectangleOrigin();
      },
      _setRectangleOrigin() {
        let t = this._startMarker.getLatLng();
        t &&
          (this._layerGroup.addLayer(this._layer),
          this._layer.setLatLngs([t, t]),
          this._hintMarker.on("move", this._syncRectangleSize, this));
      },
      _syncHintMarker(t) {
        if ((this._hintMarker.setLatLng(t.latlng), this.options.snappable)) {
          let i = t;
          (i.target = this._hintMarker), this._handleSnapping(i);
        }
        let e =
          this._layerGroup && this._layerGroup.hasLayer(this._layer)
            ? this._layer.getLatLngs()
            : [this._hintMarker.getLatLng()];
        this._fireChange(e, "Draw");
      },
      _syncRectangleSize() {
        let t = mn(this._startMarker.getLatLng(), this._map),
          e = mn(this._hintMarker.getLatLng(), this._map),
          i = L.PM.Utils._getRotatedRectangle(
            t,
            e,
            this.options.rectangleAngle || 0,
            this._map
          );
        if (
          (this._layer.setLatLngs(i),
          this.options.cursorMarker && this._styleMarkers)
        ) {
          let r = [];
          i.forEach((n) => {
            !n.equals(t, 1e-8) && !n.equals(e, 1e-8) && r.push(n);
          }),
            r.forEach((n, a) => {
              try {
                this._styleMarkers[a].setLatLng(n);
              } catch {}
            });
        }
        this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, this._hintMarker),
          this.checkCollision(this._layer, this._layer);
      },
      _findCorners() {
        let t = this._layer.getLatLngs()[0];
        return L.PM.Utils._getRotatedRectangle(
          t[0],
          t[2],
          this.options.rectangleAngle || 0,
          this._map
        );
      },
      _finishShape(t) {
        if (
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          !this.checkCollision(this._hintMarker, this._layer))
        )
          return;
        let e = this._hintMarker.getLatLng(),
          i = this._startMarker.getLatLng();
        if (
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer()) ||
          i.equals(e)
        )
          return;
        let r = L.rectangle([i, e], this.options.pathOptions);
        if (this.checkCollision(r, this._layer)) {
          if (this.options.rectangleAngle) {
            let n = L.PM.Utils._getRotatedRectangle(
              i,
              e,
              this.options.rectangleAngle || 0,
              this._map
            );
            r.setLatLngs(n),
              r.pm && r.pm._setAngle(this.options.rectangleAngle || 0);
          }
          this._setPane(r, "layerPane"),
            this._finishLayer(r),
            r.addTo(this._map.pm._getContainingLayer()),
            this.addMeasurementTooltipToLayer(r),
            this._fireCreate(r),
            this.disable(),
            this.options.continueDrawing && this.enable();
        }
      },
      setStyle() {
        var t;
        (t = this._layer) == null || t.setStyle(this.options.pathOptions);
      },
    })),
    ($.CircleMarker = $.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "CircleMarker"),
          (this.toolbarButtonName = "drawCircleMarker"),
          (this._layerIsDragging = !1),
          (this._BaseCircleClass = L.CircleMarker),
          (this._minRadiusOption = "minRadiusCircleMarker"),
          (this._maxRadiusOption = "maxRadiusCircleMarker"),
          (this._editableOption = "resizeableCircleMarker"),
          (this._defaultRadius = 10);
      },
      enable(t) {
        if (
          (L.Util.setOptions(this, t),
          this.options.editable &&
            ((this.options.resizeableCircleMarker = this.options.editable),
            delete this.options.editable),
          this.initMeasurement(),
          (this._enabled = !0),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
          this._map.getContainer().classList.add("geoman-draw-cursor"),
          this.options[this._editableOption])
        ) {
          let e = {};
          L.extend(e, this.options.templineStyle),
            (e.radius = 0),
            (this._layerGroup = new L.FeatureGroup()),
            (this._layerGroup._pmTempLayer = !0),
            this._layerGroup.addTo(this._map),
            (this._layer = new this._BaseCircleClass(this._map.getCenter(), e)),
            this._setPane(this._layer, "layerPane"),
            (this._layer._pmTempLayer = !0),
            (this._centerMarker = L.marker(this._map.getCenter(), {
              icon: L.divIcon({ className: "marker-icon" }),
              draggable: !1,
              zIndexOffset: 100,
            })),
            this._setPane(this._centerMarker, "vertexPane"),
            (this._centerMarker._pmTempLayer = !0),
            (this._hintMarker = L.marker(this._map.getCenter(), {
              zIndexOffset: 110,
              icon: L.divIcon({ className: "marker-icon cursor-marker" }),
            })),
            this._setPane(this._hintMarker, "vertexPane"),
            (this._hintMarker._pmTempLayer = !0),
            this._layerGroup.addLayer(this._hintMarker),
            this.options.cursorMarker &&
              L.DomUtil.addClass(this._hintMarker._icon, "visible"),
            this.options.tooltips &&
              this._hintMarker
                .bindTooltip(N("tooltips.startCircle"), {
                  permanent: !0,
                  offset: L.point(0, 10),
                  direction: "bottom",
                  opacity: 0.8,
                })
                .openTooltip(),
            (this._hintline = L.polyline([], this.options.hintlineStyle)),
            this._setPane(this._hintline, "layerPane"),
            (this._hintline._pmTempLayer = !0),
            this._layerGroup.addLayer(this._hintline),
            this._map.on("click", this._placeCenterMarker, this);
        } else
          this._map.on("click", this._createMarker, this),
            (this._hintMarker = new this._BaseCircleClass(
              this._map.getCenter(),
              { radius: this._defaultRadius, ...this.options.templineStyle }
            )),
            this._setPane(this._hintMarker, "layerPane"),
            (this._hintMarker._pmTempLayer = !0),
            this._hintMarker.addTo(this._map),
            (this._layer = this._hintMarker),
            this.options.tooltips &&
              this._hintMarker
                .bindTooltip(N("tooltips.placeCircleMarker"), {
                  permanent: !0,
                  offset: L.point(0, 10),
                  direction: "bottom",
                  opacity: 0.8,
                })
                .openTooltip();
        this._map.on("mousemove", this._syncHintMarker, this),
          this._extendingEnable(),
          (this._otherSnapLayers = []),
          this._fireDrawStart(),
          this._setGlobalDrawMode();
      },
      _extendingEnable() {
        !this.options[this._editableOption] &&
          this.options.markerEditable &&
          this._map.eachLayer((t) => {
            this.isRelevantMarker(t) && t.pm.enable();
          }),
          this._layer.bringToBack();
      },
      disable() {
        this._enabled &&
          ((this._enabled = !1),
          this._map.getContainer().classList.remove("geoman-draw-cursor"),
          this.options[this._editableOption]
            ? (this._map.off("click", this._finishShape, this),
              this._map.off("click", this._placeCenterMarker, this),
              this._map.removeLayer(this._layerGroup))
            : (this._map.off("click", this._createMarker, this),
              this._extendingDisable(),
              this._hintMarker.remove()),
          this._map.off("mousemove", this._syncHintMarker, this),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
          this.options.snappable && this._cleanupSnapping(),
          this._fireDrawEnd(),
          this._setGlobalDrawMode());
      },
      _extendingDisable() {
        this._map.eachLayer((t) => {
          this.isRelevantMarker(t) && t.pm.disable();
        });
      },
      enabled() {
        return this._enabled;
      },
      toggle(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      _placeCenterMarker(t) {
        if (
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          !this.checkCollision(this._hintMarker, this._layer))
        )
          return;
        this._layerGroup.addLayer(this._layer),
          this._layerGroup.addLayer(this._centerMarker);
        let e = this._hintMarker.getLatLng();
        this._layerGroup.addLayer(this._layer),
          this._centerMarker.setLatLng(e),
          this._map.off("click", this._placeCenterMarker, this),
          this._map.on("click", this._finishShape, this),
          this._placeCircleCenter();
      },
      _placeCircleCenter() {
        let t = this._centerMarker.getLatLng();
        t &&
          (this._layer.setLatLng(t),
          this._hintMarker.on("move", this._syncHintLine, this),
          this._hintMarker.on("move", this._syncCircleRadius, this),
          this._hintMarker.setTooltipContent(N("tooltips.finishCircle")),
          this._fireCenterPlaced(),
          this._fireChange(this._layer.getLatLng(), "Draw"));
      },
      _syncHintLine() {
        let t = this._centerMarker.getLatLng(),
          e = this._getNewDestinationOfHintMarker();
        this._hintline.setLatLngs([t, e]);
      },
      _syncCircleRadius() {
        let t = this._centerMarker.getLatLng(),
          e = this._hintMarker.getLatLng(),
          i = this._distanceCalculation(t, e);
        this.options[this._minRadiusOption] &&
        i < this.options[this._minRadiusOption]
          ? this._layer.setRadius(this.options[this._minRadiusOption])
          : this.options[this._maxRadiusOption] &&
            i > this.options[this._maxRadiusOption]
          ? this._layer.setRadius(this.options[this._maxRadiusOption])
          : this._layer.setRadius(i),
          this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, this._hintMarker);
      },
      _syncHintMarker(t) {
        if (
          (this._hintMarker.setLatLng(t.latlng),
          this._hintMarker.setLatLng(this._getNewDestinationOfHintMarker()),
          this.options.snappable)
        ) {
          let r = t;
          (r.target = this._hintMarker), this._handleSnapping(r);
        }
        this._handleHintMarkerSnapping();
        let e = this.checkCollision(this._layer, this._layer);
        if (this.options[this._editableOption])
          this._setColorOfCollisionLayer(this._hintline, !e),
            this._calcMeasurement(this._layer);
        else {
          this._calcMeasurement(this._hintMarker);
          let r = N("tooltips.placeCircleMarker"),
            n = this.showMeasurementTooltip(this._hintMarker, this._hintMarker);
          this.unbindTooltips(),
            this._hintMarker.unbindTooltip(),
            this.setTooltip(r + n, this._hintMarker);
        }
        let i =
          this._layerGroup && this._layerGroup.hasLayer(this._centerMarker)
            ? this._centerMarker.getLatLng()
            : this._hintMarker.getLatLng();
        this._fireChange(i, "Draw");
      },
      isRelevantMarker(t) {
        return (
          t instanceof L.CircleMarker &&
          !(t instanceof L.Circle) &&
          t.pm &&
          !t._pmTempLayer
        );
      },
      _createMarker(t) {
        if (
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer()) ||
          !t.latlng ||
          this._layerIsDragging ||
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          !this.checkCollision(this._hintMarker, this._hintMarker))
        )
          return;
        let e = this._hintMarker.getLatLng(),
          i = new this._BaseCircleClass(e, {
            radius: this._defaultRadius,
            ...this.options.pathOptions,
          });
        this._setPane(i, "layerPane"),
          this._finishLayer(i),
          this.addMeasurementTooltipToLayer(i),
          i.addTo(this._map.pm._getContainingLayer()),
          this._extendingCreateMarker(i),
          this._fireCreate(i),
          this._cleanupSnapping(),
          this.options.continueDrawing || this.disable(),
          this._calcMeasurement(this._hintMarker);
        let r = N("tooltips.placeCircleMarker"),
          n = this.showMeasurementTooltip(this._hintMarker, this._hintMarker);
        this.unbindTooltips(),
          this._hintMarker.unbindTooltip(),
          this.setTooltip(r + n, this._hintMarker);
      },
      _extendingCreateMarker(t) {
        t.pm && this.options.markerEditable && t.pm.enable();
      },
      _finishShape(t) {
        if (
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer()) ||
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          this._shape !== "CircleMarker" &&
            !this.checkCollision(this._hintMarker, this._layer)) ||
          (this._shape !== "CircleMarker" &&
            !this.checkCollision(this._layer, this._layer))
        )
          return;
        let e = this._centerMarker.getLatLng(),
          i = this._defaultRadius;
        if (this.options[this._editableOption]) {
          let a = this._hintMarker.getLatLng();
          (i = this._distanceCalculation(e, a)),
            this.options[this._minRadiusOption] &&
            i < this.options[this._minRadiusOption]
              ? (i = this.options[this._minRadiusOption])
              : this.options[this._maxRadiusOption] &&
                i > this.options[this._maxRadiusOption] &&
                (i = this.options[this._maxRadiusOption]);
        }
        let r = { ...this.options.pathOptions, radius: i },
          n = new this._BaseCircleClass(e, r);
        this._setPane(n, "layerPane"),
          this._finishLayer(n),
          n.addTo(this._map.pm._getContainingLayer()),
          n.pm && n.pm._updateHiddenPolyCircle(),
          this.options[this._editableOption] &&
            this.addMeasurementTooltipToLayer(n),
          this._fireCreate(n),
          this.disable(),
          this.options.continueDrawing && this.enable();
      },
      _getNewDestinationOfHintMarker() {
        let t = this._hintMarker.getLatLng();
        if (this.options[this._editableOption]) {
          if (!this._layerGroup.hasLayer(this._centerMarker)) return t;
          let e = this._centerMarker.getLatLng(),
            i = this._distanceCalculation(e, t);
          this.options[this._minRadiusOption] &&
          i < this.options[this._minRadiusOption]
            ? (t = We(this._map, e, t, this._getMinDistanceInMeter()))
            : this.options[this._maxRadiusOption] &&
              i > this.options[this._maxRadiusOption] &&
              (t = We(this._map, e, t, this._getMaxDistanceInMeter()));
        }
        return t;
      },
      _getMinDistanceInMeter() {
        return L.PM.Utils.pxRadiusToMeterRadius(
          this.options[this._minRadiusOption],
          this._map,
          this._centerMarker.getLatLng()
        );
      },
      _getMaxDistanceInMeter() {
        return L.PM.Utils.pxRadiusToMeterRadius(
          this.options[this._maxRadiusOption],
          this._map,
          this._centerMarker.getLatLng()
        );
      },
      _handleHintMarkerSnapping() {
        if (this.options[this._editableOption]) {
          if (this._hintMarker._snapped) {
            let t = this._centerMarker.getLatLng(),
              e = this._hintMarker.getLatLng(),
              i = this._distanceCalculation(t, e);
            this._layerGroup.hasLayer(this._centerMarker) &&
              (this.options[this._minRadiusOption] &&
              i < this.options[this._minRadiusOption]
                ? this._hintMarker.setLatLng(this._hintMarker._orgLatLng)
                : this.options[this._maxRadiusOption] &&
                  i > this.options[this._maxRadiusOption] &&
                  this._hintMarker.setLatLng(this._hintMarker._orgLatLng));
          }
          this._hintMarker.setLatLng(this._getNewDestinationOfHintMarker());
        }
      },
      setStyle() {
        var e, i;
        let t = {};
        L.extend(t, this.options.templineStyle),
          this.options[this._editableOption] && (t.radius = 0),
          (e = this._layer) == null || e.setStyle(t),
          (i = this._hintline) == null ||
            i.setStyle(this.options.hintlineStyle);
      },
      _distanceCalculation(t, e) {
        return this._map.project(t).distanceTo(this._map.project(e));
      },
    })),
    ($.Circle = $.CircleMarker.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "Circle"),
          (this.toolbarButtonName = "drawCircle"),
          (this._BaseCircleClass = L.Circle),
          (this._minRadiusOption = "minRadiusCircle"),
          (this._maxRadiusOption = "maxRadiusCircle"),
          (this._editableOption = "resizableCircle"),
          (this._defaultRadius = 100);
      },
      _extendingEnable() {},
      _extendingDisable() {},
      _extendingCreateMarker() {},
      isRelevantMarker() {},
      _getMinDistanceInMeter() {
        return this.options[this._minRadiusOption];
      },
      _getMaxDistanceInMeter() {
        return this.options[this._maxRadiusOption];
      },
      _distanceCalculation(t, e) {
        return this._map.distance(t, e);
      },
    }));
  var Pn = Q(Tr(), 1);
  function Wu(t, e, i) {
    i === void 0 && (i = {});
    var r = kt(t),
      n = kt(e),
      a = ft(n[1] - r[1]),
      s = ft(n[0] - r[0]),
      o = ft(r[1]),
      l = ft(n[1]),
      u =
        Math.pow(Math.sin(a / 2), 2) +
        Math.pow(Math.sin(s / 2), 2) * Math.cos(o) * Math.cos(l);
    return xo(2 * Math.atan2(Math.sqrt(u), Math.sqrt(1 - u)), i.units);
  }
  var Ht = Wu;
  function Qu(t) {
    var e = t[0],
      i = t[1],
      r = t[2],
      n = t[3],
      a = Ht(t.slice(0, 2), [r, i]),
      s = Ht(t.slice(0, 2), [e, n]);
    if (a >= s) {
      var o = (i + n) / 2;
      return [e, o - (r - e) / 2, r, o + (r - e) / 2];
    } else {
      var l = (e + r) / 2;
      return [l - (n - i) / 2, i, l + (n - i) / 2, n];
    }
  }
  var th = Qu;
  function eh(t, e) {
    e === void 0 && (e = {});
    var i = e.precision,
      r = e.coordinates,
      n = e.mutate;
    if (
      ((i = i == null || isNaN(i) ? 6 : i),
      (r = r == null || isNaN(r) ? 3 : r),
      !t)
    )
      throw new Error("<geojson> is required");
    if (typeof i != "number") throw new Error("<precision> must be a number");
    if (typeof r != "number") throw new Error("<coordinates> must be a number");
    (n === !1 || n === void 0) && (t = JSON.parse(JSON.stringify(t)));
    var a = Math.pow(10, i);
    return (
      wi(t, function (s) {
        ih(s, a, r);
      }),
      t
    );
  }
  function ih(t, e, i) {
    t.length > i && t.splice(i, t.length);
    for (var r = 0; r < t.length; r++) t[r] = Math.round(t[r] * e) / e;
    return t;
  }
  var rh = eh;
  function Dn(t, e, i) {
    if ((i === void 0 && (i = {}), i.final === !0)) return nh(t, e);
    var r = kt(t),
      n = kt(e),
      a = ft(r[0]),
      s = ft(n[0]),
      o = ft(r[1]),
      l = ft(n[1]),
      u = Math.sin(s - a) * Math.cos(l),
      p =
        Math.cos(o) * Math.sin(l) - Math.sin(o) * Math.cos(l) * Math.cos(s - a);
    return Bi(Math.atan2(u, p));
  }
  function nh(t, e) {
    var i = Dn(e, t);
    return (i = (i + 180) % 360), i;
  }
  function An(t, e, i, r) {
    r === void 0 && (r = {});
    var n = kt(t),
      a = ft(n[0]),
      s = ft(n[1]),
      o = ft(i),
      l = Bo(e, r.units),
      u = Math.asin(
        Math.sin(s) * Math.cos(l) + Math.cos(s) * Math.sin(l) * Math.cos(o)
      ),
      p =
        a +
        Math.atan2(
          Math.sin(o) * Math.sin(l) * Math.cos(s),
          Math.cos(l) - Math.sin(s) * Math.sin(u)
        ),
      c = Bi(p),
      b = Bi(u);
    return Xt([c, b], r.properties);
  }
  function ah(t, e, i) {
    i === void 0 && (i = {});
    var r = Xt([1 / 0, 1 / 0], { dist: 1 / 0 }),
      n = 0;
    return (
      Si(t, function (a) {
        for (var s = Et(a), o = 0; o < s.length - 1; o++) {
          var l = Xt(s[o]);
          l.properties.dist = Ht(e, l, i);
          var u = Xt(s[o + 1]);
          u.properties.dist = Ht(e, u, i);
          var p = Ht(l, u, i),
            c = Math.max(l.properties.dist, u.properties.dist),
            b = Dn(l, u),
            x = An(e, c, b + 90, i),
            w = An(e, c, b - 90, i),
            F = wt(
              ge([x.geometry.coordinates, w.geometry.coordinates]),
              ge([l.geometry.coordinates, u.geometry.coordinates])
            ),
            O = null;
          F.features.length > 0 &&
            ((O = F.features[0]),
            (O.properties.dist = Ht(e, O, i)),
            (O.properties.location = n + Ht(l, O, i))),
            l.properties.dist < r.properties.dist &&
              ((r = l), (r.properties.index = o), (r.properties.location = n)),
            u.properties.dist < r.properties.dist &&
              ((r = u),
              (r.properties.index = o + 1),
              (r.properties.location = n + p)),
            O &&
              O.properties.dist < r.properties.dist &&
              ((r = O), (r.properties.index = o)),
            (n += p);
        }
      }),
      r
    );
  }
  var sh = ah;
  function oh(t, e) {
    if (!t) throw new Error("line is required");
    if (!e) throw new Error("splitter is required");
    var i = jr(t),
      r = jr(e);
    if (i !== "LineString") throw new Error("line must be LineString");
    if (r === "FeatureCollection")
      throw new Error("splitter cannot be a FeatureCollection");
    if (r === "GeometryCollection")
      throw new Error("splitter cannot be a GeometryCollection");
    var n = rh(e, { precision: 7 });
    switch (r) {
      case "Point":
        return ir(t, n);
      case "MultiPoint":
        return Fn(t, n);
      case "LineString":
      case "MultiLineString":
      case "Polygon":
      case "MultiPolygon":
        return Fn(t, wt(t, n));
    }
  }
  function Fn(t, e) {
    var i = [],
      r = (0, Pn.default)();
    return (
      Si(e, function (n) {
        if (
          (i.forEach(function (o, l) {
            o.id = l;
          }),
          !i.length)
        )
          (i = ir(t, n).features),
            i.forEach(function (o) {
              o.bbox || (o.bbox = th(me(o)));
            }),
            r.load(Ft(i));
        else {
          var a = r.search(n);
          if (a.features.length) {
            var s = On(n, a);
            (i = i.filter(function (o) {
              return o.id !== s.id;
            })),
              r.remove(s),
              _e(ir(s, n), function (o) {
                i.push(o), r.insert(o);
              });
          }
        }
      }),
      Ft(i)
    );
  }
  function ir(t, e) {
    var i = [],
      r = Et(t)[0],
      n = Et(t)[t.geometry.coordinates.length - 1];
    if (rr(r, kt(e)) || rr(n, kt(e))) return Ft([t]);
    var a = (0, Pn.default)(),
      s = Vi(t);
    a.load(s);
    var o = a.search(e);
    if (!o.features.length) return Ft([t]);
    var l = On(e, o),
      u = [r],
      p = wo(
        s,
        function (c, b, x) {
          var w = Et(b)[1],
            F = kt(e);
          return x === l.id
            ? (c.push(F), i.push(ge(c)), rr(F, w) ? [F] : [F, w])
            : (c.push(w), c);
        },
        u
      );
    return p.length > 1 && i.push(ge(p)), Ft(i);
  }
  function On(t, e) {
    if (!e.features.length) throw new Error("lines must contain features");
    if (e.features.length === 1) return e.features[0];
    var i,
      r = 1 / 0;
    return (
      _e(e, function (n) {
        var a = sh(n, t),
          s = a.properties.dist;
        s < r && ((i = n), (r = s));
      }),
      i
    );
  }
  function rr(t, e) {
    return t[0] === e[0] && t[1] === e[1];
  }
  var Rn = oh,
    lh = Q(vt());
  ($.Cut = $.Polygon.extend({
    initialize(t) {
      (this._map = t),
        (this._shape = "Cut"),
        (this.toolbarButtonName = "cutPolygon");
    },
    enable(t) {
      $.Polygon.prototype.enable.call(this, t),
        L.Util.setOptions(this, {
          requireContainment: null,
          preventIntersection: null,
        });
    },
    _finishShape() {
      if (
        ((this._editedLayers = []),
        (!this.options.allowSelfIntersection &&
          (this._handleSelfIntersection(!0, this._layer.getLatLngs()[0]),
          this._doesSelfIntersect)) ||
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer()))
      )
        return;
      if (
        this._autoTraceEnabled &&
        this.options.autoTracing &&
        ((this._lastMouseLatLng = this._layer.getLatLngs()[0]),
        this._autoTraceCalculatePath(!0),
        this._autoTraceTempCoords.length > 0)
      ) {
        let i = this._autoTraceCurrentSnapLatLng;
        this._addAutoTraceLatLngs(!0),
          i &&
            this._layer.getLatLngs()[this._layer.getLatLngs().length - 1] !==
              i &&
            this._layer.addLatLng(i);
      }
      let t = this._layer.getLatLngs();
      if (t.length <= 2) return;
      let e = L.polygon(t, this.options.pathOptions);
      (e._latlngInfos = this._layer._latlngInfo),
        this.cut(e),
        this._cleanupSnapping(),
        this._otherSnapLayers.splice(this._tempSnapLayerIndex, 1),
        delete this._tempSnapLayerIndex,
        this._editedLayers.forEach(({ layer: i, originalLayer: r }) => {
          this._fireCut(r, i, r),
            this._fireCut(this._map, i, r),
            r.pm._fireEdit();
        }),
        (this._editedLayers = []),
        this.disable(),
        this.options.continueDrawing && this.enable();
    },
    cut(t) {
      let e = this._map._layers,
        i = t._latlngInfos || [];
      Object.keys(e)
        .map((r) => e[r])
        .filter((r) => r.pm)
        .filter((r) => !r._pmTempLayer)
        .filter(
          (r) =>
            (!L.PM.optIn && !r.options.pmIgnore) ||
            (L.PM.optIn && r.options.pmIgnore === !1)
        )
        .filter(
          (r) =>
            !!(
              r instanceof L.Polyline ||
              (this.options.allowCircleCut && r instanceof L.Circle)
            )
        )
        .filter((r) => r !== t)
        .filter((r) => r.pm.options.allowCutting)
        .filter((r) =>
          this.options.layersToCut &&
          L.Util.isArray(this.options.layersToCut) &&
          this.options.layersToCut.length > 0
            ? this.options.layersToCut.indexOf(r) > -1
            : !0
        )
        .filter((r) => !this._layerGroup.hasLayer(r))
        .filter((r) => {
          r instanceof L.Circle && (r = L.PM.Utils.circleToPolygon(r, 360));
          try {
            let n = !!wt(t.toGeoJSON(15), r.toGeoJSON(15)).features.length > 0;
            return n || (r instanceof L.Polyline && !(r instanceof L.Polygon))
              ? n
              : !!Ui(t.toGeoJSON(15), r.toGeoJSON(15));
          } catch {
            return (
              r instanceof L.Polygon &&
                console.error("You can't cut polygons with self-intersections"),
              !1
            );
          }
        })
        .forEach((r) => {
          let n;
          if (r instanceof L.Polygon) {
            n = L.polygon(r.getLatLngs());
            let l = n.getLatLngs();
            i.forEach((u) => {
              if (u && u.snapInfo) {
                let { latlng: p } = u,
                  c = this._calcClosestLayer(p, [n]);
                if (c && c.segment && c.distance < this.options.snapDistance) {
                  let { segment: b } = c;
                  if (b && b.length === 2) {
                    let {
                      indexPath: x,
                      parentPath: w,
                      newIndex: F,
                    } = L.PM.Utils._getIndexFromSegment(l, b);
                    (x.length > 1 ? (0, lh.default)(l, w) : l).splice(F, 0, p);
                  }
                }
              }
            });
          } else
            r instanceof L.Circle
              ? (n = L.PM.Utils.circleToPolygon(r, 360))
              : (n = r);
          let a = this._cutLayer(t, n),
            s = L.geoJSON(a, r.options);
          s.getLayers().length === 1 && ([s] = s.getLayers()),
            this._setPane(s, "layerPane");
          let o = s.addTo(this._map.pm._getContainingLayer());
          if (
            (o.pm.enable(r.pm.options),
            o.pm.disable(),
            (r._pmTempLayer = !0),
            (t._pmTempLayer = !0),
            r.remove(),
            r.removeFrom(this._map.pm._getContainingLayer()),
            t.remove(),
            t.removeFrom(this._map.pm._getContainingLayer()),
            o.getLayers &&
              o.getLayers().length === 0 &&
              this._map.pm.removeLayer({ target: o }),
            o instanceof L.LayerGroup
              ? (o.eachLayer((l) => {
                  l.pm && l.pm.addMeasurementTooltipToLayer(l),
                    this._addDrawnLayerProp(l);
                }),
                this._addDrawnLayerProp(o))
              : (o.pm.addMeasurementTooltipToLayer(o),
                this._addDrawnLayerProp(o)),
            this.options.layersToCut &&
              L.Util.isArray(this.options.layersToCut) &&
              this.options.layersToCut.length > 0)
          ) {
            let l = this.options.layersToCut.indexOf(r);
            l > -1 && this.options.layersToCut.splice(l, 1);
          }
          this._editedLayers.push({ layer: o, originalLayer: r });
        });
    },
    _cutLayer(t, e) {
      let i = L.geoJSON(),
        r;
      if (e instanceof L.Polygon) r = Ll(e.toGeoJSON(15), t.toGeoJSON(15));
      else {
        let n = bl(e);
        n.forEach((a) => {
          let s = Rn(a, t.toGeoJSON(15)),
            o;
          s && s.features.length > 0 ? (o = L.geoJSON(s)) : (o = L.geoJSON(a)),
            o.getLayers().forEach((l) => {
              yt(t.toGeoJSON(15), l.toGeoJSON(15)) || l.addTo(i);
            });
        }),
          n.length > 1 ? (r = Cl(i)) : (r = i.toGeoJSON(15));
      }
      return r;
    },
    _change: L.Util.falseFn,
  })),
    ($.Text = $.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "Text"),
          (this.toolbarButtonName = "drawText");
      },
      enable(t) {
        L.Util.setOptions(this, t),
          (this._enabled = !0),
          this._map.on("click", this._createMarker, this),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
          (this._hintMarker = L.marker(this._map.getCenter(), {
            interactive: !1,
            zIndexOffset: 100,
            icon: L.divIcon({ className: "marker-icon cursor-marker" }),
          })),
          this._setPane(this._hintMarker, "vertexPane"),
          (this._hintMarker._pmTempLayer = !0),
          this._hintMarker.addTo(this._map),
          this.options.cursorMarker &&
            L.DomUtil.addClass(this._hintMarker._icon, "visible"),
          this.options.tooltips &&
            this._hintMarker
              .bindTooltip(N("tooltips.placeText"), {
                permanent: !0,
                offset: L.point(0, 10),
                direction: "bottom",
                opacity: 0.8,
              })
              .openTooltip(),
          (this._layer = this._hintMarker),
          this._map.on("mousemove", this._syncHintMarker, this),
          this._map.getContainer().classList.add("geoman-draw-cursor"),
          this._fireDrawStart(),
          this._setGlobalDrawMode();
      },
      disable() {
        var t;
        this._enabled &&
          ((this._enabled = !1),
          this._map.off("click", this._createMarker, this),
          (t = this._hintMarker) == null || t.remove(),
          this._map.getContainer().classList.remove("geoman-draw-cursor"),
          this._map.off("mousemove", this._syncHintMarker, this),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
          this.options.snappable && this._cleanupSnapping(),
          this._fireDrawEnd(),
          this._setGlobalDrawMode());
      },
      enabled() {
        return this._enabled;
      },
      toggle(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      _syncHintMarker(t) {
        if ((this._hintMarker.setLatLng(t.latlng), this.options.snappable)) {
          let e = t;
          (e.target = this._hintMarker), this._handleSnapping(e);
        }
      },
      _createMarker(t) {
        var n, a, s, o, l;
        if (
          !t.latlng ||
          (this.options.requireSnapToFinish &&
            !this._hintMarker._snapped &&
            !this._isFirstLayer()) ||
          (this._hintMarker._snapped || this._hintMarker.setLatLng(t.latlng),
          !this.checkCollision(this._hintMarker, this._hintMarker))
        )
          return;
        let e = this._hintMarker.getLatLng();
        if (
          ((this.textArea = this._createTextArea()),
          (n = this.options.textOptions) == null ? void 0 : n.className)
        ) {
          let u = this.options.textOptions.className.split(" ");
          this.textArea.classList.add(...u);
        }
        let i = this._createTextIcon(this.textArea),
          r = new L.Marker(e, {
            textMarker: !0,
            _textMarkerOverPM: !0,
            icon: i,
          });
        if (
          ((a = this.options.textOptions) != null &&
            a.textMarkerCentered &&
            (r.options.textMarkerCentered = !0),
          this._setPane(r, "markerPane"),
          this._finishLayer(r),
          r.pm || (r.options.draggable = !1),
          r.addTo(this._map.pm._getContainingLayer()),
          r.pm)
        ) {
          (r.pm.textArea = this.textArea),
            L.setOptions(r.pm, {
              removeIfEmpty:
                ((s = this.options.textOptions) == null
                  ? void 0
                  : s.removeIfEmpty) ?? !0,
            });
          let u =
            ((o = this.options.textOptions) == null
              ? void 0
              : o.focusAfterDraw) ?? !0;
          r.pm._createTextMarker(u),
            (l = this.options.textOptions) != null &&
              l.text &&
              r.pm.setText(this.options.textOptions.text);
        }
        this._fireCreate(r),
          this._cleanupSnapping(),
          this.disable(),
          this.options.continueDrawing && this.enable();
      },
      _createTextArea() {
        let t = document.createElement("textarea");
        return (
          (t.readOnly = !0), t.classList.add("pm-textarea", "pm-disabled"), t
        );
      },
      _createTextIcon(t) {
        return L.divIcon({ className: "pm-text-marker", html: t });
      },
    }));
  function In(t, e, i) {
    if (((i = i || {}), !Gn(i))) throw new Error("options is invalid");
    var r = i.bbox,
      n = i.id;
    if (t === void 0) throw new Error("geometry is required");
    if (e && e.constructor !== Object)
      throw new Error("properties must be an Object");
    r && Nn(r), n && jn(n);
    var a = { type: "Feature" };
    return (
      n && (a.id = n),
      r && (a.bbox = r),
      (a.properties = e || {}),
      (a.geometry = t),
      a
    );
  }
  function uh(t, e) {
    if (((e = e || {}), !Gn(e))) throw new Error("options is invalid");
    var i = e.bbox,
      r = e.id;
    if (!t) throw new Error("No features passed");
    if (!Array.isArray(t)) throw new Error("features must be an Array");
    i && Nn(i), r && jn(r);
    var n = { type: "FeatureCollection" };
    return r && (n.id = r), i && (n.bbox = i), (n.features = t), n;
  }
  function hh(t) {
    return !isNaN(t) && t !== null && !Array.isArray(t);
  }
  function Gn(t) {
    return !!t && t.constructor === Object;
  }
  function Nn(t) {
    if (!t) throw new Error("bbox is required");
    if (!Array.isArray(t)) throw new Error("bbox must be an Array");
    if (t.length !== 4 && t.length !== 6)
      throw new Error("bbox must be an Array of 4 or 6 numbers");
    t.forEach(function (e) {
      if (!hh(e)) throw new Error("bbox must only contain numbers");
    });
  }
  function jn(t) {
    if (!t) throw new Error("id is required");
    if (["string", "number"].indexOf(typeof t) === -1)
      throw new Error("id must be a number or a string");
  }
  function ph(t, e) {
    var i,
      r,
      n,
      a,
      s,
      o,
      l,
      u,
      p,
      c,
      b = 0,
      x = t.type === "FeatureCollection",
      w = t.type === "Feature",
      F = x ? t.features.length : 1;
    for (i = 0; i < F; i++) {
      for (
        o = x ? t.features[i].geometry : w ? t.geometry : t,
          u = x ? t.features[i].properties : w ? t.properties : {},
          p = x ? t.features[i].bbox : w ? t.bbox : void 0,
          c = x ? t.features[i].id : w ? t.id : void 0,
          l = o ? o.type === "GeometryCollection" : !1,
          s = l ? o.geometries.length : 1,
          n = 0;
        n < s;
        n++
      ) {
        if (((a = l ? o.geometries[n] : o), a === null)) {
          if (e(null, b, u, p, c) === !1) return !1;
          continue;
        }
        switch (a.type) {
          case "Point":
          case "LineString":
          case "MultiPoint":
          case "Polygon":
          case "MultiLineString":
          case "MultiPolygon": {
            if (e(a, b, u, p, c) === !1) return !1;
            break;
          }
          case "GeometryCollection": {
            for (r = 0; r < a.geometries.length; r++)
              if (e(a.geometries[r], b, u, p, c) === !1) return !1;
            break;
          }
          default:
            throw new Error("Unknown Geometry Type");
        }
      }
      b++;
    }
  }
  function ch(t, e) {
    ph(t, function (i, r, n, a, s) {
      var o = i === null ? null : i.type;
      switch (o) {
        case null:
        case "Point":
        case "LineString":
        case "Polygon":
          return e(In(i, n, { bbox: a, id: s }), r, 0) === !1 ? !1 : void 0;
      }
      var l;
      switch (o) {
        case "MultiPoint":
          l = "Point";
          break;
        case "MultiLineString":
          l = "LineString";
          break;
        case "MultiPolygon":
          l = "Polygon";
          break;
      }
      for (var u = 0; u < i.coordinates.length; u++) {
        var p = i.coordinates[u],
          c = { type: l, coordinates: p };
        if (e(In(c, n), r, u) === !1) return !1;
      }
    });
  }
  function dh(t) {
    if (!t) throw new Error("geojson is required");
    var e = [];
    return (
      ch(t, function (i) {
        e.push(i);
      }),
      uh(e)
    );
  }
  var gh = dh;
  ($.Split = $.Line.extend({
    initialize(t) {
      (this._map = t),
        (this._shape = "Split"),
        (this.toolbarButtonName = "splitMode");
    },
    enable(t) {
      $.Line.prototype.enable.call(this, t),
        L.Util.setOptions(this, {
          autoTracing: !1,
          requireContainment: null,
          preventIntersection: null,
        });
    },
    _finishShape() {
      if (
        ((this._editedLayers = []),
        !this.options.allowSelfIntersection &&
          (this._handleSelfIntersection(!1), this._doesSelfIntersect))
      )
        return;
      let t = this._layer.getLatLngs(),
        e = L.polyline(t, this.options.pathOptions);
      this._split(e),
        this._cleanupSnapping(),
        this._otherSnapLayers.splice(this._tempSnapLayerIndex, 1),
        delete this._tempSnapLayerIndex,
        this._editedLayers.forEach(
          ({ layer: i, splitLayer: r, originalLayer: n }) => {
            this._fireSplit(n, r, i, n),
              this._fireSplit(this._map, r, i, n),
              n.pm._fireEdit();
          }
        ),
        (this._editedLayers = []),
        this.disable(),
        this.options.continueDrawing && this.enable();
    },
    _split(t) {
      let e = this._map._layers;
      (this.options.splitOnlyMarkedLayers =
        this.options.splitOnlyMarkedLayers || !1),
        Object.keys(e)
          .map((i) => e[i])
          .filter((i) => i.pm)
          .filter((i) => !i._pmTempLayer)
          .filter(
            (i) =>
              (!L.PM.optIn && !i.options.pmIgnore) ||
              (L.PM.optIn && i.options.pmIgnore === !1)
          )
          .filter((i) => i instanceof L.Polyline)
          .filter((i) => i !== t)
          .filter((i) => !this._layerGroup.hasLayer(i))
          .filter(
            (i) =>
              (!this.options.splitOnlyMarkedLayers &&
                i.options.splitMark !== !1) ||
              (this.options.splitOnlyMarkedLayers && i.options.splitMark === !0)
          )
          .filter((i) => {
            try {
              return !!wt(t.toGeoJSON(15), i.toGeoJSON(15)).features.length > 0;
            } catch {
              return (
                console.error(
                  "You cant split polygons with self-intersections"
                ),
                !1
              );
            }
          })
          .forEach((i) => {
            let r = this._splitLayer(t, i);
            if (!r) return;
            let n = L.geoJSON(r, i.options);
            n.getLayers().length === 1 && ([n] = n.getLayers()),
              this._setPane(n, "layerPane");
            let a = n.addTo(this._map.pm._getContainingLayer());
            this._addDrawnLayerProp(a),
              a.pm.enable(this.options),
              a.pm.disable(),
              (i._pmTempLayer = !0),
              (t._pmTempLayer = !0),
              i.remove(),
              i.removeFrom(this._map.pm._getContainingLayer()),
              t.remove(),
              t.removeFrom(this._map.pm._getContainingLayer()),
              a.getLayers &&
                a.getLayers().length === 0 &&
                this._map.pm.removeLayer({ target: a }),
              a instanceof L.LayerGroup
                ? (a.eachLayer((s) => {
                    s.pm && s.pm.addMeasurementTooltipToLayer(s),
                      this._addDrawnLayerProp(s);
                  }),
                  this._addDrawnLayerProp(a))
                : (a.pm.addMeasurementTooltipToLayer(a),
                  this._addDrawnLayerProp(a)),
              this._editedLayers.push({
                layer: a,
                originalLayer: i,
                splitLayer: t,
              });
          });
    },
    _splitLayer(t, e) {
      let i;
      try {
        let r = L.geoJSON();
        e instanceof L.Polygon
          ? (L.geoJSON(gh(e.toGeoJSON(15)))
              .getLayers()
              .forEach((n) => {
                let a = Ul(t, n, this._map).toGeoJSON(15);
                a ? r.addData(a) : r.addData(n.toGeoJSON(15));
              }),
            (i = r.toGeoJSON(15)))
          : (i = Rn(e.toGeoJSON(15), t.toGeoJSON(15)));
      } catch (r) {
        console.error(r), (i = null);
      }
      return i;
    },
  })),
    ($.CutCircle = $.Circle.extend({
      initialize(t) {
        (this._map = t),
          (this._shape = "CutCircle"),
          (this.toolbarButtonName = "cutPolygon"),
          (this._BaseCircleClass = L.Circle),
          (this._minRadiusOption = "minRadiusCircle"),
          (this._maxRadiusOption = "maxRadiusCircle"),
          (this._editableOption = "resizableCircle"),
          (this._defaultRadius = 100);
      },
      _finishShape() {
        this._editedLayers = [];
        let t = this._map && this._map.pm._isCRSSimple(),
          e = L.PM.Utils.circleToPolygon(this._layer, 500, !t).getLatLngs(),
          i = L.polygon(e, this.options.pathOptions);
        (i._latlngInfos = this._layer._latlngInfo),
          this.cut(i),
          this._cleanupSnapping(),
          this._otherSnapLayers.splice(this._tempSnapLayerIndex, 1),
          delete this._tempSnapLayerIndex,
          this._editedLayers.forEach(({ layer: r, originalLayer: n }) => {
            this._fireCut(n, r, n),
              this._fireCut(this._map, r, n),
              n.pm._fireEdit();
          }),
          (this._editedLayers = []),
          this.disable(),
          this.options.continueDrawing && this.enable();
      },
      cut(t) {
        L.PM.Draw.Cut.prototype.cut.call(this, t);
      },
      _cutLayer() {
        return L.PM.Draw.Cut.prototype._cutLayer.apply(this, arguments);
      },
    })),
    ($.Freehand = $.extend({
      includes: [ri],
      initialize(t) {
        (this._map = t),
          (this._shape = "Freehand"),
          (this.toolbarButtonName = "drawFreehand"),
          (this._doesSelfIntersect = !1);
      },
      enable(t) {
        this._enabled && this.disable(),
          L.Util.setOptions(this, t),
          this._setFreehandOptions(),
          this.initMeasurement(),
          (this._enabled = !0),
          (this._layerGroup = new L.FeatureGroup()),
          (this._layerGroup._pmTempLayer = !0),
          this._layerGroup.addTo(this._map),
          (this._hintMarker = L.marker(this._map.getCenter(), {
            interactive: !1,
            zIndexOffset: 100,
            icon: L.divIcon({ className: "marker-icon cursor-marker" }),
          })),
          this._setPane(this._hintMarker, "vertexPane"),
          (this._hintMarker._pmTempLayer = !0),
          this._layerGroup.addLayer(this._hintMarker),
          this.options.cursorMarker &&
            L.DomUtil.addClass(this._hintMarker._icon, "visible"),
          this.options.tooltips &&
            this._hintMarker
              .bindTooltip(N("tooltips.freehand-start"), {
                permanent: !0,
                offset: L.point(0, 10),
                direction: "bottom",
                opacity: 0.8,
              })
              .openTooltip(),
          this._map.getContainer().classList.add("geoman-draw-cursor"),
          (this._latlngs = []),
          this.options.freehandOptions.fill
            ? ((this._handleAsPolygon = !0),
              (this._layer = L.polygon(
                [
                  [0, 0],
                  [0, 0],
                ],
                { ...this.options.freehandOptions, smoothFactor: 0 }
              )))
            : ((this._handleAsPolygon = !1),
              (this._layer = L.polyline(
                [
                  [0, 0],
                  [0, 0],
                ],
                { ...this.options.freehandOptions, smoothFactor: 0 }
              ))),
          (this._layer.pm = {
            measurements: {},
            _shape: this._handleAsPolygon ? "Polygon" : "Line",
          }),
          (this.options.measurements.segmentLength = !1),
          L.DomEvent.on(
            this._map.getContainer(),
            "pointerdown",
            this._onMouseDown,
            this
          ),
          L.DomEvent.on(document, "pointermove", this._onMouseMove, this),
          L.DomEvent.on(document, "pointerup", this._onMouseUp, this),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0),
          this._fireDrawStart(),
          this._setGlobalDrawMode();
      },
      disable() {
        this._enabled &&
          ((this._enabled = !1),
          this._cleanupDrawing(),
          this._map.getContainer().classList.remove("geoman-draw-cursor"),
          L.DomEvent.off(
            this._map.getContainer(),
            "pointerdown",
            this._onMouseDown,
            this
          ),
          L.DomEvent.off(document, "pointermove", this._onMouseMove, this),
          L.DomEvent.off(document, "pointerup", this._onMouseUp, this),
          this._map.removeLayer(this._layerGroup),
          this._tempMapDraggingEnabled &&
            (this._map.dragging.enable(), delete this._tempMapDraggingEnabled),
          this._tempMapScrollWheelZoomEnabled &&
            (this._map.scrollWheelZoom.enable(),
            delete this._tempMapScrollWheelZoomEnabled),
          this.tempMapDoubleClickZoomEnabled &&
            (this._map.doubleClickZoom.enable(),
            delete this.tempMapDoubleClickZoomEnabled),
          this.options.snappable && this._cleanupSnapping(),
          this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !1),
          this._fireDrawEnd(),
          this._setGlobalDrawMode());
      },
      enabled() {
        return this._enabled;
      },
      toggle(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      _onMouseDown(t) {
        var r, n, a;
        this._drawing = !0;
        let e = this._map.mouseEventToLatLng(t);
        if (
          (this._layer.setLatLngs([e, e]),
          !this.checkCollision(this._layer, this._layer))
        )
          return;
        this._layer.addTo(this._layerGroup),
          L.DomEvent.on(document, "mousedown", this._preventTextSelection),
          this._map
            .getContainer()
            .classList.add("freehand-disable-pointer-events"),
          (this._tempMapDraggingEnabled =
            (r = this._map.dragging) == null ? void 0 : r.enabled()),
          this._map.dragging.disable(),
          (this._tempMapScrollWheelZoomEnabled =
            (n = this._map.scrollWheelZoom) == null ? void 0 : n.enabled()),
          this._map.scrollWheelZoom.disable(),
          (this.tempMapDoubleClickZoomEnabled =
            (a = this._map.doubleClickZoom) == null ? void 0 : a.enabled()),
          this._map.doubleClickZoom.disable(),
          this._cleanupDrawing(),
          (this.bufferSize = 4),
          (this.buffer = []);
        let i = this._map.mouseEventToContainerPoint(t);
        this._appendToBuffer(i);
      },
      _onMouseMove(t) {
        if ((this._syncHintMarker(t), this._drawing)) {
          t.preventDefault();
          let e, i, r;
          if (
            (this._isCollisionActive() &&
              ((e = this.buffer.slice()),
              (i = this._latlngs.slice()),
              (r = this._lastLatLng)),
            this._appendToBuffer(this._map.mouseEventToContainerPoint(t)),
            this._updateSvgPath(),
            !this.checkCollision(this._layer, this._layer))
          ) {
            (this.buffer = e),
              (this._latlngs = i),
              (this._lastLatLng = r),
              this._layer.setLatLngs(this._latlngs),
              this._layer.addLatLng(this._lastLatLng);
            return;
          }
          (this._layer.pm.measurements = this._calcMeasurement(this._layer)),
            this.showMeasurementTooltip(this._layer, this._hintMarker);
        }
      },
      _onMouseUp(t) {
        (this._drawing = !1),
          this._layer.removeFrom(this._layerGroup),
          this._tempMapDraggingEnabled &&
            (this._map.dragging.enable(), delete this._tempMapDraggingEnabled),
          this._tempMapScrollWheelZoomEnabled &&
            (this._map.scrollWheelZoom.enable(),
            delete this._tempMapScrollWheelZoomEnabled),
          this.tempMapDoubleClickZoomEnabled &&
            (this._map.doubleClickZoom.enable(),
            delete this.tempMapDoubleClickZoomEnabled),
          this._map
            .getContainer()
            .classList.remove("freehand-disable-pointer-events"),
          L.DomEvent.off(document, "mousedown", this._preventTextSelection),
          this._finishShape(t);
      },
      _appendToBuffer(t) {
        for (this.buffer.push(t); this.buffer.length > this.bufferSize; )
          this.buffer.shift();
      },
      _getAveragePoint(t) {
        let e = this.buffer.length;
        if (e % 2 === 1 || e >= this.bufferSize) {
          let i = 0,
            r = 0,
            n,
            a,
            s = 0;
          for (a = t; a < e; a += 1)
            (s += 1), (n = this.buffer[a]), (i += n.x), (r += n.y);
          return { x: i / s, y: r / s };
        }
        return null;
      },
      _updateSvgPath() {
        let t = this._getAveragePoint(0);
        if (t) {
          this._latlngs.push(this._map.containerPointToLatLng(t));
          for (let e = 2; e < this.buffer.length; e += 2)
            (t = this._getAveragePoint(e)),
              (this._lastLatLng = this._map.containerPointToLatLng(t));
          this._layer.setLatLngs(this._latlngs),
            this._layer.addLatLng(this._lastLatLng);
        }
      },
      _getLatLngs() {
        return this._lastLatLng
          ? [...this._latlngs, this._lastLatLng]
          : this._latlngs || [];
      },
      _finishShape() {
        if (this._getLatLngs().length > 0) {
          let t;
          this.options.freehandOptions.fill
            ? (t = L.polygon(this._getLatLngs(), this.options.pathOptions))
            : (t = L.polyline(this._getLatLngs(), this.options.pathOptions)),
            this._setPane(t, "layerPane"),
            this._finishLayer(t),
            delete t.pm._shape,
            t.addTo(this._map.pm._getContainingLayer()),
            this.addMeasurementTooltipToLayer(t),
            this._fireCreate(t),
            this.disable(),
            this.options.continueDrawing && this.enable();
        }
        this._cleanupDrawing();
      },
      _preventTextSelection(t) {
        t.preventDefault();
      },
      _syncHintMarker(t) {
        this._hintMarker.setLatLng(this._map.mouseEventToLatLng(t));
      },
      _cleanupDrawing() {
        (this.buffer = []), (this._latlngs = []), (this._lastLatLng = null);
      },
      _setFreehandOptions() {
        this.options.freehandOptions = L.Util.extend(
          {},
          L.Polyline.prototype.options,
          this.options.freehandOptions
        );
      },
    })),
    ($.Lasso = $.Freehand.extend({
      APPEND_MODE: "APPEND",
      SUBTRACT_MODE: "SUBTRACT",
      RESET_MODE: "RESET",
      CONTAIN_SELECT_MODE: "CONTAIN",
      INTERSECT_SELECT_MODE: "INTERSECT",
      includes: [ri],
      initialize(t) {
        (this._map = t),
          (this._shape = "Lasso"),
          (this.toolbarButtonName = "lassoMode"),
          (this._mode = this.RESET_MODE),
          (this._selectionMode = this.CONTAIN_SELECT_MODE);
      },
      enable(t = {}) {
        switch (
          (L.PM.Draw.Freehand.prototype.enable.call(this, t),
          this.options.tooltips &&
            this._hintMarker
              .bindTooltip(N("tooltips.lasso-start"), {
                permanent: !0,
                offset: L.point(0, 10),
                direction: "bottom",
                opacity: 0.8,
              })
              .openTooltip(),
          t.mode)
        ) {
          case this.APPEND_MODE:
            this.setAppendMode();
            break;
          case this.SUBTRACT_MODE:
            this.setSubtractMode();
            break;
          case this.RESET_MODE:
            this.setResetMode();
            break;
        }
        switch (t.selectMode) {
          case this.INTERSECT_SELECT_MODE:
            this.setIntersectSelectMode();
            break;
          case this.CONTAIN_SELECT_MODE:
            this.setContainSelectMode();
            break;
        }
        this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0);
      },
      _setFreehandOptions() {
        (this.options.freehandOptions = L.Util.extend(
          {},
          L.Polyline.prototype.options,
          this.options.lassoDrawOptions,
          { fill: !0 }
        )),
          (this.options.measurements = {});
      },
      _finishShape(t) {
        if (this._getLatLngs().length > 0) {
          let e = L.polygon(this._getLatLngs()),
            i = e.getBounds(),
            r = e.toGeoJSON(),
            n = this._map && this._map.pm._isCRSSimple(),
            a = this.getMode();
          t && t.ctrlKey && (a = this.APPEND_MODE),
            a === this.RESET_MODE && this._map.pm.cleanupSelection();
          let s = this._getRelevantLayers().filter((o) => {
            let l,
              u,
              p = o;
            if (
              (o instanceof L.ImageOverlay
                ? (p = L.rectangle(o.getBounds()))
                : p instanceof L.CircleMarker &&
                  (p = L.PM.Utils.circleToPolygon(o, 150, !n)),
              p instanceof L.Polyline)
            ) {
              if (((l = p.getBounds()), !l || !l.isValid())) return !1;
            } else if (((u = p.getLatLng()), !u)) return !1;
            if (this._selectionMode === this.CONTAIN_SELECT_MODE) {
              if (!i.contains(l || u) || !yt(r, p.toGeoJSON())) return !1;
              if (
                p instanceof L.Polyline &&
                !(p instanceof L.Polygon) &&
                p.getLatLngs().find((c) => {
                  let b = ve([c.lng, c.lat]);
                  return !Ou(b, r);
                })
              )
                return !0;
            } else if (
              (l && !i.intersects(l)) ||
              (u && !i.contains(u)) ||
              !wn(r, p.toGeoJSON())
            )
              return !1;
            if (a === this.SUBTRACT_MODE) {
              if (!this._map.pm.isLayerSelected(o)) return !1;
              this._map.pm.removeSelection(o);
            } else {
              if (this._map.pm.isLayerSelected(o)) return !1;
              this._map.pm.addSelection(o);
            }
            return !0;
          });
          this._fireLassoSelect(
            this._map,
            this._getLatLngs(),
            s,
            this.getSelectedLayers()
          );
        }
      },
      _getRelevantLayers() {
        return L.PM.Utils.findLayers(this._map).filter((t) =>
          this._isRelevantForLasso(t)
        );
      },
      _isRelevantForLasso(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.lassoSelectable
        );
      },
      setAppendMode() {
        (this._mode = this.APPEND_MODE),
          this.enabled() &&
            this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0);
      },
      setSubtractMode() {
        (this._mode = this.SUBTRACT_MODE),
          this.enabled() &&
            this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0);
      },
      setResetMode() {
        (this._mode = this.RESET_MODE),
          this.enabled() &&
            this._map.pm.Toolbar.toggleButton(this.toolbarButtonName, !0);
      },
      setIntersectSelectMode() {
        this._selectionMode = this.INTERSECT_SELECT_MODE;
      },
      setContainSelectMode() {
        this._selectionMode = this.CONTAIN_SELECT_MODE;
      },
      getMode() {
        return this._mode;
      },
      getSelectMode() {
        return this._selectionMode;
      },
      cleanupSelection() {
        this._map.pm.cleanupSelection();
      },
      getSelectedLayers() {
        return this._map.pm.getSelectedLayers();
      },
    }));
  var nr = Q(Or());
  $.CustomShape = $.extend({
    _activeOptions: {},
    initialize(t) {
      (this._map = t),
        (this._shape = "CustomShape"),
        (this.toolbarButtonName = "drawCustomShape");
    },
    enable(t, e) {
      L.Util.setOptions(this, e),
        (this._activeOptions = (0, nr.default)(this.options)),
        this._enabled && this.disable(),
        (this._enabled = !0),
        (this._layerGroup = new L.FeatureGroup()),
        (this._layerGroup._pmTempLayer = !0),
        this._layerGroup.addTo(this._map);
      let i;
      if (typeof t == "string") {
        let n = this._map.pm.getCustomShapes()[t];
        n &&
          ((i = n.geojson),
          n.options && L.Util.extend(this._activeOptions, n.options));
      } else i = t;
      if (!i) {
        this.disable();
        return;
      }
      this._activeGeoJSON = i;
      let r = (0, nr.default)(this._activeOptions.customShapeGeoJSONOptions);
      r.style === void 0 && (r.style = this._activeOptions.templineStyle),
        r.pointToLayer === void 0 &&
          (r.pointToLayer = (n, a) =>
            L.marker(a, this._activeOptions.markerStyle)),
        (this._layer = L.geoJSON(i, { ...r }).addTo(this._layerGroup)),
        (this._layer._pmTempLayer = !0),
        this._layer.eachLayer((n) => {
          (n._pmTempLayer = !0),
            (n.pm.options.measurement = {}),
            n.pm.unbindTooltips(),
            n.unbindTooltip();
        }),
        this._map.on("mousemove", this._moveCustomShapeWithMousemove, this),
        this._map.on("click", this._finishShape, this),
        this._map.pm.Toolbar.toggleButton("drawCustomShape", !0),
        this._map.getContainer().classList.add("geoman-draw-cursor"),
        (this._hintMarker = L.marker(this._map.getCenter(), {
          interactive: !1,
          zIndexOffset: 100,
          icon: L.divIcon({ className: "marker-icon cursor-marker" }),
        })),
        this._setPane(this._hintMarker, "vertexPane"),
        (this._hintMarker._pmTempLayer = !0),
        this._layerGroup.addLayer(this._hintMarker),
        this.options.tooltips &&
          this._hintMarker
            .bindTooltip(N("tooltips.placeCustomShape"), {
              permanent: !0,
              offset: L.point(0, 10),
              direction: "bottom",
              opacity: 0.8,
            })
            .openTooltip(),
        this._fireDrawStart(),
        this._setGlobalDrawMode();
    },
    disable() {
      this._enabled &&
        ((this._enabled = !1),
        this._layerGroup && this._layerGroup.removeFrom(this._map),
        this._map.off("mousemove", this._moveCustomShapeWithMousemove, this),
        this._map.off("click", this._finishShape, this),
        this._map.getContainer().classList.remove("geoman-draw-cursor"),
        this._map.pm.Toolbar.toggleButton("drawCustomShape", !1),
        this._fireDrawEnd(),
        this._setGlobalDrawMode());
    },
    enabled() {
      return this._enabled;
    },
    toggle(t, e) {
      this.enabled() ? this.disable() : this.enable(t, e);
    },
    _moveCustomShapeWithMousemove(t) {
      if (
        (this._hintMarker.setLatLng(t.latlng),
        this._layer instanceof L.LayerGroup)
      ) {
        let e = this._layer.getBounds().getCenter(),
          i = { lat: t.latlng.lat - e.lat, lng: t.latlng.lng - e.lng };
        this._layer.eachLayer((r) => {
          L.PM.Utils.moveLayerBy(r, i), this.checkCollision(r, this._layer);
        });
      } else
        L.PM.Utils.moveLayerTo(this._layer, t.latlng),
          this.checkCollision(this._layer, this._layer);
    },
    _finishShape(t) {
      let e = (0, nr.default)(this._activeOptions.customShapeGeoJSONOptions);
      e.style === void 0 && (e.style = this._activeOptions.pathOptions),
        e.pointToLayer === void 0 &&
          (e.pointToLayer = (r, n) =>
            L.marker(n, this._activeOptions.markerStyle));
      let i = L.geoJSON(this._activeGeoJSON, { ...e }).addTo(this._map);
      if (i instanceof L.LayerGroup) {
        let r = i.getBounds().getCenter(),
          n = { lat: t.latlng.lat - r.lat, lng: t.latlng.lng - r.lng },
          a = !1;
        if (
          (i.eachLayer((s) => {
            let o = L.PM.Utils.copyLayer(s);
            if (
              (L.PM.Utils.moveLayerBy(o, n),
              !this.checkCollision(o, this._layer))
            ) {
              a = !0;
              return;
            }
            this._addNewLayer(o);
          }),
          a)
        )
          return;
      } else {
        let r = L.PM.Utils.copyLayer(i);
        if (
          (L.PM.Utils.moveLayerTo(r, t.latlng),
          !this.checkCollision(r, this._layer))
        )
          return;
        this._addNewLayer(r);
      }
      i.removeFrom(this._map),
        this._activeOptions.continueDrawing || this.disable();
    },
    _addNewLayer(t) {
      t instanceof L.Marker
        ? this._setPane(t, "markerPane")
        : (this._setPane(t, "layerPane"),
          t.setStyle(this._activeOptions.pathOptions)),
        this._addDrawnLayerProp(t),
        t.pm && ((t.pm._map = this._map), t.pm.addMeasurementTooltipToLayer(t)),
        t.addTo(this._map.pm._getContainingLayer()),
        this._fireCreate(t);
    },
  });
  var _h = Q(vt()),
    mh = {
      _initPinning() {
        this.options.allowPinning && this._assignPinEvents(this._markers);
      },
      _disablePinning(t = this._markers) {
        t.forEach((e) => {
          if (Array.isArray(e)) {
            this._disablePinning(e);
            return;
          }
          e.off("dragstart", this._onPinnedMarkerDragStart, this);
        });
      },
      _assignPinEvents(t) {
        t.forEach((e) => {
          if (Array.isArray(e)) {
            this._assignPinEvents(e);
            return;
          }
          e.off("dragstart", this._onPinnedMarkerDragStart, this),
            e.on("dragstart", this._onPinnedMarkerDragStart, this);
        });
      },
      _onPinnedMarkerDragStart(t) {
        (this.pinnedVertices = []), (this._enabledLayers = []);
        let e = t.target,
          i = e.getLatLng();
        (this.relevantLayers = []),
          L.PM.Utils.findLayers(this._map).forEach((n) => {
            this._isRelevantForPinning(n) &&
              this._layer !== n &&
              this.relevantLayers.push(n);
          }),
          this.relevantLayers.forEach((n) => {
            let a =
                n instanceof L.Marker || n instanceof L.CircleMarker
                  ? [n.getLatLng()]
                  : n.getLatLngs(),
              s = {
                indexPaths: L.PM.Utils.findDeepCoordIndex(a, i, !1),
                layer: n,
              };
            Object.keys(s.indexPaths).length > 0 &&
              (this.pinnedVertices.push(s),
              (n._pmTempLayer = !0),
              n.pm.enabled() && (this._enabledLayers.push(n), n.pm.disable()),
              s.layer instanceof L.Polyline &&
                s.layer.pm &&
                !s.layer.pm.options.allowSelfIntersection &&
                ((s.layer.pm._coordsBeforeEdit = gt(
                  s.layer,
                  s.layer.getLatLngs()
                )),
                !s.layer.pm.options.allowSelfIntersection &&
                s.layer.pm.options.allowSelfIntersectionEdit &&
                s.layer.pm.hasSelfIntersection()
                  ? (console.warn(
                      "allowSelfIntersectionEdit doesn't work with pinning."
                    ),
                    (s.layer.pm._markerAllowedToDrag = !1))
                  : (s.layer.pm._markerAllowedToDrag = null)));
          });
        let r = t.type.includes("pm:") ? "pm:" : "";
        this.pinnedVertices.length > 0 &&
          (e.on(`${r}drag`, this._applyAnchorLatLng, this),
          e.off(`${r}dragend`, this._onPinnedMarkerDragEnd, this),
          e.on(`${r}dragend`, this._onPinnedMarkerDragEnd, this),
          this.pinnedVertices.forEach(({ layer: n, indexPaths: a }) => {
            (n.pm || this)._fireMarkerDragStart(
              t,
              a == null ? void 0 : a.indexPath
            );
          }));
      },
      _onPinnedMarkerDragEnd(t) {
        let e = t.target;
        if (this.pinnedVertices.length > 0) {
          this._applyAnchorLatLng({ target: e, latlng: e.getLatLng() });
          let i = t.type.includes("pm:") ? "pm:" : "";
          e.off(`${i}drag`, this._applyAnchorLatLng, this),
            this.pinnedVertices.forEach(({ layer: r, indexPaths: n }) => {
              if ((delete r._pmTempLayer, r instanceof L.Polyline && r.pm)) {
                let s = r.pm.hasSelfIntersection();
                s &&
                  r.pm.options.allowSelfIntersectionEdit &&
                  r.pm._markerAllowedToDrag &&
                  (s = !1),
                  !r.pm.options.allowSelfIntersection && s
                    ? (r.setLatLngs(r.pm._coordsBeforeEdit),
                      (r.pm._coordsBeforeEdit = null),
                      r.pm._handleLayerStyle(),
                      r.pm._fireLayerReset(t, n.indexPath))
                    : !r.pm.options.allowSelfIntersection &&
                      r.pm.options.allowSelfIntersectionEdit &&
                      r.pm._handleLayerStyle();
              }
              let a = r.pm || this;
              a._fireMarkerDragEnd(t, n == null ? void 0 : n.indexPath),
                a._fireEdit(r);
            });
        }
        this._enabledLayers.forEach((i) => {
          i.pm.enable();
        }),
          (this.pinnedVertices = []),
          (this._enabledLayers = []);
      },
      _applyAnchorLatLng(t) {
        let { target: e } = t,
          i = e.getLatLng();
        this.pinnedVertices.forEach((r) => {
          var p, c;
          let n =
              r.layer instanceof L.Marker || r.layer instanceof L.CircleMarker,
            a = r.layer instanceof L.Rectangle,
            s = n ? [r.layer.getLatLng()] : r.layer.getLatLngs(),
            { indexPath: o, index: l, parentPath: u } = r.indexPaths;
          if (((o.length > 1 ? (0, _h.default)(s, u) : s).splice(l, 1, i), n))
            r.layer.setLatLng(s[0]),
              r.layer.pm &&
                r.layer instanceof L.CircleMarker &&
                r.layer.pm._updateHiddenPolyCircle();
          else if (a) {
            let b = (l + 2) % 4,
              x = s[0][b],
              w = L.PM.Utils._getRotatedRectangle(
                i,
                x,
                ((p = r.layer.pm) == null ? void 0 : p._angle) || 0,
                this._map
              );
            r.layer.setLatLngs(w),
              (r.indexPaths = L.PM.Utils.findDeepCoordIndex(
                r.layer.getLatLngs(),
                i,
                !1
              ));
          } else
            r.layer instanceof L.Polyline && r.layer.pm
              ? !r.layer.pm.options.allowSelfIntersection &&
                r.layer.pm.options.allowSelfIntersectionEdit &&
                r.layer.pm.hasSelfIntersection() &&
                r.layer.pm._markerAllowedToDrag === !1
                ? (r.layer.setLatLngs(r.layer.pm._coordsBeforeEdit),
                  r.layer.pm._handleLayerStyle())
                : (this.options.allowSelfIntersection ||
                    r.layer.pm._handleLayerStyle(),
                  r.layer.setLatLngs(s))
              : r.layer.setLatLngs(s);
          (r.layer.pm || this)._fireMarkerDrag(
            t,
            (c = r.indexPaths) == null ? void 0 : c.indexPath
          );
        });
      },
      _isRelevantForPinning(t) {
        return (
          t.pm &&
          !(t instanceof L.LayerGroup) &&
          ((!L.PM.optIn && !t.options.pmIgnore) ||
            (L.PM.optIn && t.options.pmIgnore === !1)) &&
          !t._pmTempLayer &&
          t.pm.options.allowPinning &&
          (t._latlng || (t._latlngs && t._latlngs.length > 0))
        );
      },
    },
    fh = mh,
    yh = {
      enableLayerDrag() {
        if (!this.options.draggable || !this._layer._map) return;
        this.disable(),
          (this._layerDragEnabled = !0),
          this._map || (this._map = this._layer._map),
          (this._layer instanceof L.Marker ||
            this._layer instanceof L.ImageOverlay) &&
            L.DomEvent.on(
              this._getDOMElem(),
              "dragstart",
              this._stopDOMImageDrag
            ),
          this._layer.dragging && this._layer.dragging.disable(),
          (this._tempDragCoord = null),
          ee(this._layer) instanceof L.Canvas
            ? (this._layer.on("mouseout", this.removeDraggingClass, this),
              this._layer.on("mouseover", this.addDraggingClass, this))
            : this.addDraggingClass(),
          (this._originalMapDragState = this._layer._map.dragging._enabled),
          (this._safeToCacheDragState = !0);
        let t = this._getDOMElem();
        t &&
          (ee(this._layer) instanceof L.Canvas
            ? (this._layer.on(
                "touchstart mousedown",
                this._dragMixinOnMouseDown,
                this
              ),
              this._map.pm._addTouchEvents(t))
            : L.DomEvent.on(
                t,
                "touchstart mousedown",
                this._simulateMouseDownEvent,
                this
              )),
          (this._layer instanceof L.CircleMarker ||
            this._layer instanceof L.Marker) &&
            this.options.measurement &&
            this._layer.on("drag", this._measurementDrag, this),
          this._fireDragEnable();
      },
      disableLayerDrag() {
        (this._layerDragEnabled = !1),
          ee(this._layer) instanceof L.Canvas
            ? (this._layer.off("mouseout", this.removeDraggingClass, this),
              this._layer.off("mouseover", this.addDraggingClass, this))
            : this.removeDraggingClass(),
          this._originalMapDragState &&
            this._dragging &&
            this._map.dragging.enable(),
          (this._safeToCacheDragState = !1),
          this._layer.dragging && this._layer.dragging.disable();
        let t = this._getDOMElem();
        t &&
          (ee(this._layer) instanceof L.Canvas
            ? (this._layer.off(
                "touchstart mousedown",
                this._dragMixinOnMouseDown,
                this
              ),
              this._map.pm._removeTouchEvents(t))
            : L.DomEvent.off(
                t,
                "touchstart mousedown",
                this._simulateMouseDownEvent,
                this
              )),
          (this._layer instanceof L.CircleMarker ||
            this._layer instanceof L.Marker) &&
            this._layer.off("drag", this._measurementDrag, this),
          this._layerDragged && this._fireUpdate(),
          (this._layerDragged = !1),
          this._fireDragDisable();
      },
      dragging() {
        return this._dragging;
      },
      layerDragEnabled() {
        return !!this._layerDragEnabled;
      },
      _simulateMouseDownEvent(t) {
        let e = t.touches ? t.touches[0] : t,
          i = { originalEvent: e, target: this._layer };
        return (
          (i.containerPoint = this._map.mouseEventToContainerPoint(e)),
          (i.latlng = this._map.containerPointToLatLng(i.containerPoint)),
          this._dragMixinOnMouseDown(i),
          !1
        );
      },
      _simulateMouseMoveEvent(t) {
        let e = t.touches ? t.touches[0] : t,
          i = { originalEvent: e, target: this._layer };
        return (
          (i.containerPoint = this._map.mouseEventToContainerPoint(e)),
          (i.latlng = this._map.containerPointToLatLng(i.containerPoint)),
          this._dragMixinOnMouseMove(i),
          !1
        );
      },
      _simulateMouseUpEvent(t) {
        let e = {
          originalEvent: t.touches ? t.touches[0] : t,
          target: this._layer,
        };
        return (
          t.type.indexOf("touch") === -1 &&
            ((e.containerPoint = this._map.mouseEventToContainerPoint(t)),
            (e.latlng = this._map.containerPointToLatLng(e.containerPoint))),
          this._dragMixinOnMouseUp(e),
          !1
        );
      },
      _dragMixinOnMouseDown(t) {
        if (t.originalEvent.button > 0) return;
        this._overwriteEventIfItComesFromMarker(t);
        let e = t._fromLayerSync,
          i = this._syncLayers("_dragMixinOnMouseDown", t);
        if (
          (this._layer instanceof L.Marker &&
            (this.options.snappable && !e && !i
              ? this._initSnappableMarkers()
              : this._disableSnapping()),
          this._layer instanceof L.CircleMarker)
        ) {
          let n = "resizeableCircleMarker";
          this._layer instanceof L.Circle && (n = "resizableCircle"),
            this.options.snappable && !e && !i
              ? this._layer.pm.options[n] || this._initSnappableMarkersDrag()
              : this._layer.pm.options[n]
              ? this._layer.pm._disableSnapping()
              : this._layer.pm._disableSnappingDrag();
        }
        this._safeToCacheDragState &&
          ((this._originalMapDragState = this._layer._map.dragging._enabled),
          (this._safeToCacheDragState = !1)),
          (this._tempDragCoord = t.latlng);
        let r;
        if (this._layer instanceof L.Marker) r = this._layer.getLatLng();
        else if (
          this._layer instanceof L.CircleMarker &&
          !(this._layer instanceof L.Circle)
        ) {
          let n = L.PM.Utils.pxRadiusToMeterRadius(
              this._layer.getRadius(),
              this._map,
              this._layer.getLatLng()
            ),
            a = L.circle(this._layer.getLatLng(), { radius: n });
          r = L.PM.Utils.circleToPolygon(a).getBounds().getCenter();
        } else r = this._layer.getBounds().getCenter();
        (this._deltaLatLng = {
          lat: t.latlng.lat - r.lat,
          lng: t.latlng.lng - r.lng,
        }),
          L.DomEvent.on(
            this._map.getContainer(),
            "touchend mouseup",
            this._simulateMouseUpEvent,
            this
          ),
          L.DomEvent.on(
            this._map.getContainer(),
            "touchmove mousemove",
            this._simulateMouseMoveEvent,
            this
          );
      },
      _dragMixinOnMouseMove(t) {
        this._overwriteEventIfItComesFromMarker(t);
        let e = this._getDOMElem();
        this._syncLayers("_dragMixinOnMouseMove", t),
          this._dragging ||
            ((this._dragging = !0),
            L.DomUtil.addClass(e, "leaflet-pm-dragging"),
            this._layer instanceof L.Marker || this._layer.bringToFront(),
            this._originalMapDragState && this._map.dragging.disable(),
            this._fireDragStart()),
          this._tempDragCoord || (this._tempDragCoord = t.latlng),
          this._onLayerDrag(t),
          this._layer instanceof L.CircleMarker &&
            this._layer.pm._updateHiddenPolyCircle();
      },
      _dragMixinOnMouseUp(t) {
        let e = this._getDOMElem();
        return (
          this._syncLayers("_dragMixinOnMouseUp", t),
          this._originalMapDragState && this._map.dragging.enable(),
          (this._safeToCacheDragState = !0),
          L.DomEvent.off(
            this._map.getContainer(),
            "touchmove mousemove",
            this._simulateMouseMoveEvent,
            this
          ),
          L.DomEvent.off(
            this._map.getContainer(),
            "touchend mouseup",
            this._simulateMouseUpEvent,
            this
          ),
          this._dragging
            ? (this._layer instanceof L.CircleMarker &&
                this._layer.pm._updateHiddenPolyCircle(),
              this.checkCollision(this._layer, this._layer),
              (this._layerDragged = !0),
              window.setTimeout(() => {
                (this._dragging = !1),
                  e && L.DomUtil.removeClass(e, "leaflet-pm-dragging"),
                  this._fireDragEnd(),
                  this._fireEdit(),
                  (this._layerEdited = !0);
              }, 10),
              !0)
            : !1
        );
      },
      _onLayerDrag(t) {
        let { latlng: e } = t,
          i = {
            lat: e.lat - this._deltaLatLng.lat,
            lng: e.lng - this._deltaLatLng.lng,
          },
          r = L.PM.Utils.copyLayer(this._layer);
        L.PM.Utils.moveLayerTo(r, i),
          this.checkCollision(r, this._layer) &&
            L.PM.Utils.moveLayerTo(this._layer, i),
          this._layer instanceof L.CircleMarker ||
          this._layer instanceof L.Marker
            ? this._fireChange(this._layer.getLatLng(), "Edit")
            : this._layer instanceof L.ImageOverlay
            ? this._fireChange(this._layer.getBounds(), "Edit")
            : this._fireChange(this._layer.getLatLngs(), "Edit"),
          (t.layer = this._layer),
          this._hideMesurementTooltip(),
          this._fireDrag(t);
      },
      _hideMesurementTooltip() {
        this._layer.closeTooltip();
      },
      _measurementDrag() {
        this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, this._layer);
      },
      addDraggingClass() {
        let t = this._getDOMElem();
        t && L.DomUtil.addClass(t, "leaflet-pm-draggable");
      },
      removeDraggingClass() {
        let t = this._getDOMElem();
        t && L.DomUtil.removeClass(t, "leaflet-pm-draggable");
      },
      _getDOMElem() {
        let t = null;
        return (
          this._layer._path
            ? (t = this._layer._path)
            : this._layer._renderer && this._layer._renderer._container
            ? (t = this._layer._renderer._container)
            : this._layer._image
            ? (t = this._layer._image)
            : this._layer._icon && (t = this._layer._icon),
          t
        );
      },
      _overwriteEventIfItComesFromMarker(t) {
        t.target.getLatLng &&
          (!t.target._radius || t.target._radius <= 10) &&
          ((t.containerPoint = this._map.mouseEventToContainerPoint(
            t.originalEvent
          )),
          (t.latlng = this._map.containerPointToLatLng(t.containerPoint)));
      },
      _syncLayers(t, e) {
        if (this.enabled()) return !1;
        if (
          !e._fromLayerSync &&
          this._layer === e.target &&
          this.options.syncLayersOnDrag
        ) {
          e._fromLayerSync = !0;
          let i = [];
          if (L.Util.isArray(this.options.syncLayersOnDrag))
            (i = this.options.syncLayersOnDrag),
              this.options.syncLayersOnDrag.forEach((r) => {
                r instanceof L.LayerGroup && (i = i.concat(r.pm.getLayers(!0)));
              });
          else if (
            this.options.syncLayersOnDrag === !0 &&
            this._parentLayerGroup
          )
            for (let r in this._parentLayerGroup) {
              let n = this._parentLayerGroup[r];
              n.pm && (i = n.pm.getLayers(!0));
            }
          return (
            L.Util.isArray(i) &&
              i.length > 0 &&
              ((i = i
                .filter((r) => !!r.pm)
                .filter((r) => !!r.pm.options.draggable)),
              i.forEach((r) => {
                r !== this._layer && r.pm[t] && ((r._snapped = !1), r.pm[t](e));
              })),
            i.length > 0
          );
        }
        return !1;
      },
      _stopDOMImageDrag(t) {
        return t.preventDefault(), !1;
      },
    },
    Lh = yh,
    bh = Q(vt());
  function Ch(t, e, i, r) {
    return i.unproject(e.transform(i.project(t, r)), r);
  }
  function ar(t, e, i) {
    let r = i.getMaxZoom();
    if ((r === 1 / 0 && (r = i.getZoom()), L.Util.isArray(t))) {
      let n = [];
      return (
        t.forEach((a) => {
          n.push(ar(a, e, i));
        }),
        n
      );
    }
    return t instanceof L.LatLng ? Ch(t, e, i, r) : null;
  }
  function Ct(t, e) {
    e instanceof L.Layer && (e = e.getLatLng());
    let i = t.getMaxZoom();
    return i === 1 / 0 && (i = t.getZoom()), t.project(e, i);
  }
  function ni(t, e) {
    let i = t.getMaxZoom();
    return i === 1 / 0 && (i = t.getZoom()), t.unproject(e, i);
  }
  var Mh = {
      _onRotateStart(t) {
        this._preventRenderingMarkers(!0),
          (this._rotationOriginLatLng = this._getRotationCenter().clone()),
          (this._rotationOriginPoint = Ct(
            this._map,
            this._rotationOriginLatLng
          )),
          (this._rotationStartPoint = Ct(this._map, t.target.getLatLng())),
          (this._initialRotateLatLng = gt(this._layer)),
          (this._startAngle = this.getAngle());
        let e = gt(
          this._rotationLayer,
          this._rotationLayer.pm._rotateOrgLatLng
        );
        (this._rotationLayerCopy = L.PM.Utils.copyLayer(this._layer)),
          this._fireRotationStart(this._rotationLayer, e),
          this._fireRotationStart(this._map, e);
      },
      _onRotate(t) {
        let e = Ct(this._map, t.target.getLatLng()),
          i = this._rotationStartPoint,
          r = this._rotationOriginPoint,
          n =
            Math.atan2(e.y - r.y, e.x - r.x) - Math.atan2(i.y - r.y, i.x - r.x),
          a = this._isCollisionActive() ? gt(this._layer) : null;
        this._layer.setLatLngs(
          this._rotateLayer(
            n,
            this._initialRotateLatLng,
            this._rotationOriginLatLng,
            L.PM.Matrix.init(),
            this._map
          )
        );
        let s = this;
        function o(c, b = [], x = -1) {
          if ((x > -1 && b.push(x), L.Util.isArray(c[0])))
            c.forEach((w, F) => o(w, b.slice(), F));
          else {
            let w =
              b.length > 0 ? (0, bh.default)(s._markers, b) : s._markers[0];
            c.forEach((F, O) => {
              w[O].setLatLng(F);
            });
          }
        }
        if (this._isCollisionActive()) {
          let c;
          if (
            (this._rotationLayer instanceof L.Polygon
              ? (c = this._layer)
              : ((c = L.PM.Utils.copyLayer(this._rotationLayer)),
                c.setLatLngs(this._layer.getLatLngs()[0])),
            !this.checkCollision(c, this._rotationLayer))
          ) {
            o(this._rotationLayer.getLatLngs()), this._layer.setLatLngs(a);
            return;
          }
        }
        o(this._layer.getLatLngs());
        let l = gt(this._rotationLayer);
        this._rotationLayer.setLatLngs(
          this._rotateLayer(
            n,
            this._rotationLayer.pm._rotateOrgLatLng,
            this._rotationOriginLatLng,
            L.PM.Matrix.init(),
            this._map
          )
        );
        let u = (n * 180) / Math.PI;
        u = u < 0 ? u + 360 : u;
        let p = u + this._startAngle;
        this._setAngle(p),
          this._rotationLayer.pm._setAngle(p),
          this._fireRotation(this._rotationLayer, u, l),
          this._fireRotation(this._map, u, l),
          this._rotationLayer.pm._fireChange(
            this._rotationLayer.getLatLngs(),
            "Rotation"
          );
      },
      _onRotateEnd() {
        let t = this._startAngle;
        delete this._rotationOriginLatLng,
          delete this._rotationOriginPoint,
          delete this._rotationStartPoint,
          delete this._initialRotateLatLng,
          delete this._startAngle;
        let e = gt(
          this._rotationLayer,
          this._rotationLayer.pm._rotateOrgLatLng
        );
        (this._rotationLayer.pm._rotateOrgLatLng = gt(this._rotationLayer)),
          this._fireRotationEnd(this._rotationLayer, t, e),
          this._fireRotationEnd(this._map, t, e),
          this._rotationLayer.pm._fireEdit(this._rotationLayer, "Rotation"),
          this._preventRenderingMarkers(!1),
          (this._layerRotated = !0);
      },
      _rotateLayer(t, e, i, r, n) {
        let a = Ct(n, i);
        return (
          (this._matrix = r.clone().rotate(t, a).flip()), ar(e, this._matrix, n)
        );
      },
      _setAngle(t) {
        (t = t < 0 ? t + 360 : t), (this._angle = t % 360);
      },
      _getRotationCenter() {
        if (this._rotationCenter) return this._rotationCenter;
        let t = L.polygon(this._layer.getLatLngs(), {
            stroke: !1,
            fill: !1,
            pmIgnore: !0,
          }).addTo(this._layer._map),
          e = t.getCenter();
        return t.removeFrom(this._layer._map), e;
      },
      enableRotate() {
        if (!this.options.allowRotation) {
          this.disableRotate();
          return;
        }
        this.rotateEnabled() && this.disableRotate(),
          this._layer instanceof L.Rectangle &&
            this._angle === void 0 &&
            this.setInitAngle(
              $i(
                this._layer._map,
                this._layer.getLatLngs()[0][0],
                this._layer.getLatLngs()[0][1]
              ) || 0
            );
        let t = { fill: !1, stroke: !1, pmIgnore: !1, snapIgnore: !0 };
        (this._rotatePoly = L.polygon(this._layer.getLatLngs(), t)),
          (this._rotatePoly._pmTempLayer = !0),
          this._rotatePoly.addTo(this._layer._map),
          this._rotatePoly.pm._setAngle(this.getAngle()),
          this._rotatePoly.pm.setRotationCenter(this.getRotationCenter()),
          this._rotatePoly.pm.setOptions(
            this._layer._map.pm.getGlobalOptions()
          ),
          this._rotatePoly.pm.setOptions({
            rotate: !0,
            snappable: !1,
            hideMiddleMarkers: !0,
          }),
          (this._rotatePoly.pm._rotationLayer = this._layer),
          this._rotatePoly.pm.enable(),
          (this._rotateOrgLatLng = gt(this._layer)),
          (this._rotateEnabled = !0),
          this._layer.on("remove", this.disableRotate, this),
          this._fireRotationEnable(this._layer),
          this._fireRotationEnable(this._layer._map);
      },
      disableRotate() {
        this.rotateEnabled() &&
          (this._rotatePoly.pm._layerRotated && this._fireUpdate(),
          (this._rotatePoly.pm._layerRotated = !1),
          this._rotatePoly.pm.disable(),
          this._rotatePoly.remove(),
          this._rotatePoly.pm.setOptions({ rotate: !1 }),
          (this._rotatePoly = void 0),
          (this._rotateOrgLatLng = void 0),
          this._layer.off("remove", this.disableRotate, this),
          (this._rotateEnabled = !1),
          this._fireRotationDisable(this._layer),
          this._fireRotationDisable(this._layer._map));
      },
      rotateEnabled() {
        return !!this._rotateEnabled;
      },
      rotateLayer(t) {
        let e = this.getAngle(),
          i = this._layer.getLatLngs(),
          r = t * (Math.PI / 180);
        this._layer.setLatLngs(
          this._rotateLayer(
            r,
            this._layer.getLatLngs(),
            this._getRotationCenter(),
            L.PM.Matrix.init(),
            this._layer._map
          )
        ),
          (this._rotateOrgLatLng = L.polygon(
            this._layer.getLatLngs()
          ).getLatLngs()),
          this._setAngle(this.getAngle() + t),
          this.rotateEnabled() &&
            this._rotatePoly &&
            this._rotatePoly.pm.enabled() &&
            (this._rotatePoly.setLatLngs(
              this._rotateLayer(
                r,
                this._rotatePoly.getLatLngs(),
                this._getRotationCenter(),
                L.PM.Matrix.init(),
                this._rotatePoly._map
              )
            ),
            this._rotatePoly.pm._initMarkers());
        let n = this.getAngle() - e;
        (n = n < 0 ? n + 360 : n),
          (this._startAngle = e),
          this._fireRotation(this._layer, n, i, this._layer),
          this._fireRotation(this._map || this._layer._map, n, i, this._layer),
          delete this._startAngle,
          this._fireChange(this._layer.getLatLngs(), "Rotation");
      },
      rotateLayerToAngle(t) {
        let e = t - this.getAngle();
        this.rotateLayer(e);
      },
      getAngle() {
        return this._angle || 0;
      },
      setInitAngle(t) {
        this._setAngle(t);
      },
      getRotationCenter() {
        return this._getRotationCenter();
      },
      setRotationCenter(t) {
        (this._rotationCenter = t),
          this._rotatePoly && this._rotatePoly.pm.setRotationCenter(t);
      },
    },
    vh = Mh,
    kh = Q(Ie()),
    Eh = {
      _onScaleStart(t) {
        var o, l;
        let e = t.target,
          i = this._findCorners();
        e._oppositeCornerLatLng = i[(e._index + 2) % 4];
        let r = e.getLatLng();
        this._altKeyPressed = this._layer._map.pm.Keyboard.isAltKeyPressed();
        let n;
        (this._centerScaling =
          this._altKeyPressed || this.options.centerScaling),
          this._centerScaling
            ? ((this._initialCenter = this._getScaleCenter()),
              (n = this._initialCenter))
            : (delete this._initialCenter, (n = e._oppositeCornerLatLng));
        let a = Ct(this._map, n),
          s = Ct(this._map, r);
        (this._initialDist = a.distanceTo(s)),
          (this._initialDistX = a.x - s.x),
          (this._initialDistY = a.y - s.y),
          this.isPolygon()
            ? ((this._initialScaleLatLng = L.polygon(
                this._layer.getLatLngs()
              ).getLatLngs()),
              (this._originLatLngs = L.polygon(
                this._scaleLayer.pm._scaleOrgLatLng
              ).getLatLngs()))
            : ((this._initialScaleLatLng = L.polyline(
                this._layer.getLatLngs()
              ).getLatLngs()),
              (this._originLatLngs = L.polyline(
                this._scaleLayer.pm._scaleOrgLatLng
              ).getLatLngs())),
          (l = (o = this._scaleLayer.pm) == null ? void 0 : o.options) !=
            null &&
            l.measurements &&
            ((this._layerMesurementOptions = {
              ...this._scaleLayer.pm.options.measurements,
            }),
            (this._scaleLayer.pm.options.measurements.coordinates = !1),
            (this._scaleLayer.pm.options.measurements.segmentLength = !1)),
          this._fireScaleStart(this._scaleLayer, this._originLatLngs),
          this._fireScaleStart(this._map, this._originLatLngs);
      },
      _onScale(t) {
        let e = this._centerScaling
            ? this._initialCenter
            : t.target._oppositeCornerLatLng,
          i = Ct(this._map, t.target.getLatLng()),
          r = Ct(this._map, e);
        if (
          this._layer._map.pm.Keyboard.isShiftKeyPressed() ||
          this.options.uniformScaling
        )
          this._ratio = r.distanceTo(i) / this._initialDist;
        else {
          let u = (r.x - i.x) / this._initialDistX,
            p = (r.y - i.y) / this._initialDistY;
          this._ratio = L.point(u, p);
        }
        let n = this._isCollisionActive() ? gt(this._layer) : null;
        this._layer.setLatLngs(
          this._scaleLayerBy(
            this._ratio,
            this._initialScaleLatLng,
            e,
            L.PM.Matrix.init(),
            this._map
          )
        );
        let a = !1;
        this._isCollisionActive() &&
        !this.checkCollision(this._layer, this._scaleLayer)
          ? ((a = !0),
            this._setColorOfCollisionLayer(this._layer, !0),
            this._layer.setLatLngs(n))
          : this._setColorOfCollisionLayer(this._layer, !1);
        let s = L.rectangle(this._layer.getBounds(), { pmIgnore: !1 });
        s.pm._map = this._layer._map;
        let o = s.pm._findCorners();
        if (
          (this._cornerMarkers.forEach((u) => {
            (this._centerScaling ||
              !u.getLatLng().equals(t.target._oppositeCornerLatLng)) &&
              u.setLatLng(o[u._index]);
          }),
          a)
        )
          return;
        let l;
        this.isPolygon()
          ? (l = L.polygon(this._scaleLayer.getLatLngs()).getLatLngs())
          : (l = L.polyline(this._scaleLayer.getLatLngs()).getLatLngs()),
          this._scaleLayer.setLatLngs(
            this._scaleLayerBy(
              this._ratio,
              this._scaleLayer.pm._scaleOrgLatLng,
              e,
              L.PM.Matrix.init(),
              this._map
            )
          ),
          this._scaleLayer.pm._calcMeasurement(this._scaleLayer),
          this._scaleLayer.pm.showMeasurementTooltip(
            this._scaleLayer,
            t.target
          ),
          this._fireScale(this._scaleLayer, l),
          this._fireScale(this._map, l);
      },
      _onScaleEnd() {
        let t = L.polygon(this._scaleLayer.pm._scaleOrgLatLng).getLatLngs();
        delete this._initialDist,
          delete this._initialScaleLatLng,
          delete this._initialCenter,
          delete this._originLatLngs,
          delete this._startAngle,
          this.isPolygon()
            ? (this._scaleLayer.pm._scaleOrgLatLng = L.polygon(
                this._scaleLayer.getLatLngs()
              ).getLatLngs())
            : (this._scaleLayer.pm._scaleOrgLatLng = L.polyline(
                this._scaleLayer.getLatLngs()
              ).getLatLngs()),
          (this._scaleLayer.pm.options.measurements = (0, kh.default)(
            this._scaleLayer.pm.options.measurements,
            this._layerMesurementOptions
          )),
          this._scaleLayer.pm.addMeasurementTooltipToLayer(this._scaleLayer),
          this._fireScaleEnd(this._scaleLayer, t),
          this._fireScaleEnd(this._map, t),
          this._scaleLayer.pm._fireEdit(this._scaleLayer, "Scale");
      },
      _getScaleCenter() {
        let t = L.rectangle(this._layer.getBounds(), {
            fill: !1,
            stroke: !1,
            pmIgnore: !0,
          }).addTo(this._layer._map),
          e = t.getCenter();
        return t.removeFrom(this._layer._map), e;
      },
      _scaleLayerBy(t, e, i, r, n) {
        let a = Ct(n, i),
          s;
        if (typeof t == "number") s = L.point(t, t);
        else if (t instanceof L.Point) s = t;
        else
          throw new TypeError(
            'Wrong type for "ratio". Allowed types for ratio: number, L.Point'
          );
        return s.x <= 0 || s.y <= 0
          ? e
          : ((this._matrix = r.clone().scale(s, a)), ar(e, this._matrix, n));
      },
      _ratioFaktorConverter(t) {
        let e;
        if (typeof t == "string")
          throw new TypeError(
            'Only type "number" is allowed for faktor, you have passed a "string"'
          );
        if (typeof t != "number")
          throw new TypeError('Only type "number" is allowed for faktor');
        if (t === 0) throw new TypeError("0 is not allowed");
        if (t < 0) (t *= -1), (t += 100), (e = 1 / (t / 100));
        else if (t > 0) (t += 100), (e = 1 * (t / 100));
        else throw new TypeError(`No faktor converting happend ${t}`);
        return e;
      },
      enableScale() {
        if (!this.options.allowScale) {
          this.disableScale();
          return;
        }
        let t = {
          color: this._layer.options.color,
          ...this.options.scaleBorderStyle,
          pmIgnore: !1,
          fill: !1,
        };
        (this._scaleRect = L.rectangle(this._layer.getBounds(), t).addTo(
          this._layer._map
        )),
          this._scaleRect.pm.setOptions(this._layer._map.pm.getGlobalOptions()),
          this._scaleRect.pm.setOptions({
            scale: !0,
            snappable: !1,
            hideMiddleMarkers: !0,
            centerScaling: this.options.centerScaling,
            uniformScaling: this.options.uniformScaling,
          }),
          (this._scaleRect.pm._scaleLayer = this._layer),
          (this._scaleRect.pm._map = this._layer._map),
          (this._scaleRect._pmTempLayer = !0),
          this._scaleRect.pm.enable();
        let e = this._scaleRect.pm._findCorners();
        this._scaleRect.pm._cornerMarkers.forEach((i) => {
          i.setLatLng(e[i._index]);
        }),
          this.isPolygon()
            ? (this._scaleOrgLatLng = L.polygon(
                this._layer.getLatLngs()
              ).getLatLngs())
            : (this._scaleOrgLatLng = L.polyline(
                this._layer.getLatLngs()
              ).getLatLngs()),
          (this._scaleEnabled = !0),
          this._layer.on("remove", this.disableScale, this),
          this._fireScaleEnable(this._layer),
          this._fireScaleEnable(this._layer._map);
      },
      disableScale() {
        this.scaleEnabled() &&
          (this._scaleRect.pm.disable(),
          this._scaleRect.remove(),
          this._scaleRect.pm.setOptions({ scale: !1 }),
          (this._scaleRect = void 0),
          (this._scaleOrgLatLng = void 0),
          (this._scaleEnabled = !1),
          this._layer.off("remove", this.disableScale, this),
          this._fireScaleDisable(this._layer),
          this._fireScaleDisable(this._layer._map));
      },
      scaleEnabled() {
        return this._scaleEnabled;
      },
      scaleLayer(t) {
        let e;
        if (t != null && t.w && t != null && t.h) {
          let i = this._ratioFaktorConverter(t.w),
            r = this._ratioFaktorConverter(t.h);
          e = L.point(i, r);
        } else if (typeof t == "number") {
          let i = this._ratioFaktorConverter(t);
          e = L.point(i, i);
        } else
          throw new TypeError(
            'Only type "number" or "{w: number, h:number}" are allowed for faktor'
          );
        this._layer.setLatLngs(
          this._scaleLayerBy(
            e,
            this._layer.getLatLngs(),
            this._getScaleCenter(),
            L.PM.Matrix.init(),
            this._layer._map
          )
        ),
          this.isPolygon()
            ? (this._scaleOrgLatLng = L.polygon(
                this._layer.getLatLngs()
              ).getLatLngs())
            : (this._scaleOrgLatLng = L.polyline(
                this._layer.getLatLngs()
              ).getLatLngs()),
          this.scaleEnabled() &&
            this._scaleRect &&
            this._scaleRect.pm.enabled() &&
            (this._scaleRect.setLatLngs(
              this._scaleLayerBy(
                e,
                this._scaleRect.getLatLngs(),
                this._getScaleCenter(),
                L.PM.Matrix.init(),
                this._scaleRect._map
              )
            ),
            this._scaleRect.pm._initMarkers(),
            this._scaleRect.pm._addMarkerEvents());
      },
    },
    xh = Eh,
    Bh = L.Class.extend({
      includes: [Lh, yn, vh, Qe, fh, Yi, xh, Sn],
      options: {
        snappable: !0,
        snapDistance: 20,
        pinning: !1,
        allowSelfIntersection: !0,
        allowSelfIntersectionEdit: !1,
        preventMarkerRemoval: !1,
        removeLayerBelowMinVertexCount: !0,
        limitMarkersToCount: -1,
        hideMiddleMarkers: !1,
        snapSegment: !0,
        syncLayersOnDrag: !1,
        draggable: !0,
        allowEditing: !0,
        allowRemoval: !0,
        allowCutting: !0,
        allowRotation: !0,
        allowScale: !0,
        addVertexOn: "click",
        removeVertexOn: "contextmenu",
        removeVertexValidation: void 0,
        addVertexValidation: void 0,
        moveVertexValidation: void 0,
        resizeableCircleMarker: !1,
        resizableCircle: !0,
        limitMarkersCountGlobally: !1,
        limitMarkersToViewport: !1,
        limitMarkersToZoom: -1,
        limitMarkersToClick: !1,
        scaleBorderStyle: { dashArray: "5,5" },
        centerScaling: !0,
        uniformScaling: !0,
        allowAutoTracing: !0,
        addVertexOnClick: !1,
        allowPinning: !0,
        snapGuidesStyle: { color: "red", dashArray: [2, 5], weight: 2 },
        snapGuidesAngles: [90],
        showSnapGuides: !1,
        allowUnion: !0,
        allowDifference: !0,
        allowCopyLayer: !0,
        allowLineSimplification: !0,
        lassoSelectable: !0,
      },
      setOptions(t) {
        L.Util.setOptions(this, t);
      },
      getOptions() {
        return this.options;
      },
      applyOptions() {},
      isPolygon() {
        return this._layer instanceof L.Polygon;
      },
      getShape() {
        return this._shape;
      },
      _setPane(t, e) {
        e === "layerPane"
          ? (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.layerPane) ||
              "overlayPane")
          : e === "vertexPane"
          ? (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.vertexPane) ||
              "markerPane")
          : e === "markerPane" &&
            (t.options.pane =
              (this._map.pm.globalOptions.panes &&
                this._map.pm.globalOptions.panes.markerPane) ||
              "markerPane");
      },
      remove() {
        (this._map || this._layer._map).pm.removeLayer({ target: this._layer });
      },
      _vertexValidation(t, e) {
        let i = e.target,
          r = { layer: this._layer, marker: i, event: e },
          n = "";
        return (
          t === "move"
            ? (n = "moveVertexValidation")
            : t === "add"
            ? (n = "addVertexValidation")
            : t === "remove" && (n = "removeVertexValidation"),
          this.options[n] &&
          typeof this.options[n] == "function" &&
          !this.options[n](r)
            ? (t === "move" && (i._cancelDragEventChain = i.getLatLng()), !1)
            : ((i._cancelDragEventChain = null), !0)
        );
      },
      _vertexValidationDrag(t) {
        return t._cancelDragEventChain
          ? ((t._latlng = t._cancelDragEventChain), t.update(), !1)
          : !0;
      },
      _vertexValidationDragEnd(t) {
        return t._cancelDragEventChain
          ? ((t._cancelDragEventChain = null), !1)
          : !0;
      },
    }),
    et = Bh;
  (et.LayerGroup = L.Class.extend({
    initialize(t) {
      (this._layerGroup = t),
        (this._layers = this.getLayers()),
        this._getMap(),
        this._layers.forEach((r) => this._initLayer(r));
      let e = (r) => {
        if (r.layer._pmTempLayer) return;
        this._layers = this.getLayers();
        let n = this._layers.filter(
          (a) =>
            !a.pm._parentLayerGroup ||
            !(this._layerGroup._leaflet_id in a.pm._parentLayerGroup)
        );
        n.forEach((a) => {
          this._initLayer(a);
        }),
          n.length > 0 &&
            this._getMap() &&
            this._getMap().pm.globalEditModeEnabled() &&
            this.enabled() &&
            this.enable(this.getOptions());
      };
      this._layerGroup.on("layeradd", L.Util.throttle(e, 100, this), this),
        this._layerGroup.on(
          "layerremove",
          (r) => {
            this._removeLayerFromGroup(r.target);
          },
          this
        );
      let i = (r) => {
        r.target._pmTempLayer || (this._layers = this.getLayers());
      };
      this._layerGroup.on("layerremove", L.Util.throttle(i, 100, this), this);
    },
    enable(t, e = []) {
      e.length === 0 && (this._layers = this.getLayers()),
        (this._options = t),
        this._layers.forEach((i) => {
          i instanceof L.LayerGroup
            ? e.indexOf(i._leaflet_id) === -1 &&
              (e.push(i._leaflet_id), i.pm.enable(t, e))
            : i.pm.enable(t);
        });
    },
    disable(t = []) {
      t.length === 0 && (this._layers = this.getLayers()),
        this._layers.forEach((e) => {
          e instanceof L.LayerGroup
            ? t.indexOf(e._leaflet_id) === -1 &&
              (t.push(e._leaflet_id), e.pm.disable(t))
            : e.pm.disable();
        });
    },
    enabled(t = []) {
      return (
        t.length === 0 && (this._layers = this.getLayers()),
        !!this._layers.find((e) =>
          e instanceof L.LayerGroup
            ? t.indexOf(e._leaflet_id) === -1
              ? (t.push(e._leaflet_id), e.pm.enabled(t))
              : !1
            : e.pm.enabled()
        )
      );
    },
    toggleEdit(t, e = []) {
      e.length === 0 && (this._layers = this.getLayers()),
        (this._options = t),
        this._layers.forEach((i) => {
          i instanceof L.LayerGroup
            ? e.indexOf(i._leaflet_id) === -1 &&
              (e.push(i._leaflet_id), i.pm.toggleEdit(t, e))
            : i.pm.toggleEdit(t);
        });
    },
    _initLayer(t) {
      let e = L.Util.stamp(this._layerGroup);
      t.pm._parentLayerGroup || (t.pm._parentLayerGroup = {}),
        (t.pm._parentLayerGroup[e] = this._layerGroup);
    },
    _removeLayerFromGroup(t) {
      if (t.pm && t.pm._layerGroup) {
        let e = L.Util.stamp(this._layerGroup);
        delete t.pm._layerGroup[e];
      }
    },
    dragging() {
      return (
        (this._layers = this.getLayers()),
        this._layers ? !!this._layers.find((t) => t.pm.dragging()) : !1
      );
    },
    getOptions() {
      return this.options;
    },
    _getMap() {
      var t;
      return (
        this._map ||
        ((t = this._layers.find((e) => !!e._map)) == null ? void 0 : t._map) ||
        null
      );
    },
    getLayers(t = !1, e = !0, i = !0, r = []) {
      let n = [];
      return (
        t
          ? this._layerGroup.getLayers().forEach((a) => {
              n.push(a),
                a instanceof L.LayerGroup &&
                  r.indexOf(a._leaflet_id) === -1 &&
                  (r.push(a._leaflet_id),
                  (n = n.concat(a.pm.getLayers(!0, !0, !0, r))));
            })
          : (n = this._layerGroup.getLayers()),
        i && (n = n.filter((a) => !(a instanceof L.LayerGroup))),
        e &&
          ((n = n.filter((a) => !!a.pm)),
          (n = n.filter((a) => !a._pmTempLayer)),
          (n = n.filter(
            (a) =>
              (!L.PM.optIn && !a.options.pmIgnore) ||
              (L.PM.optIn && a.options.pmIgnore === !1)
          ))),
        n
      );
    },
    setOptions(t, e = []) {
      e.length === 0 && (this._layers = this.getLayers()),
        (this.options = t),
        this._layers.forEach((i) => {
          i.pm &&
            (i instanceof L.LayerGroup
              ? e.indexOf(i._leaflet_id) === -1 &&
                (e.push(i._leaflet_id), i.pm.setOptions(t, e))
              : i.pm.setOptions(t));
        });
    },
  })),
    (et.Marker = et.extend({
      _shape: "Marker",
      initialize(t) {
        (this._layer = t),
          (this._enabled = !1),
          this._layer.on("dragend", this._onDragEnd, this),
          this.initMeasurement();
      },
      enable(t = { draggable: !0 }) {
        if (
          (L.Util.setOptions(this, t),
          !this.options.allowEditing || !this._layer._map)
        ) {
          this.disable();
          return;
        }
        (this._map = this._layer._map),
          this.enabled() && this.disable(),
          this.applyOptions(),
          this._layer.on("remove", this.disable, this),
          (this._enabled = !0),
          this._fireEnable();
      },
      disable() {
        this.enabled() &&
          (this.disableLayerDrag(),
          this._layer.off("remove", this.disable, this),
          this._layer.off("contextmenu", this._removeMarker, this),
          this._layer.off("dragstart", this._onPinnedMarkerDragStart, this),
          this._layer.off("drag", this._onDrag, this),
          this._layerEdited && this._fireUpdate(),
          (this._layerEdited = !1),
          this._fireDisable(),
          (this._enabled = !1));
      },
      enabled() {
        return this._enabled;
      },
      toggleEdit(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      applyOptions() {
        this.initMeasurement(),
          this.options.pinning ? this._initPinning() : this._disablePinning(),
          this.options.snappable
            ? this._initSnappableMarkers()
            : this._disableSnapping(),
          this.options.draggable
            ? this.enableLayerDrag()
            : this.disableLayerDrag(),
          this.options.preventMarkerRemoval ||
            this._layer.on("contextmenu", this._removeMarker, this);
      },
      _removeMarker(t) {
        let e = t.target;
        e.remove(), this._fireRemove(e), this._fireRemove(this._map, e);
      },
      _onDragEnd() {
        this._fireEdit(),
          (this._layerEdited = !0),
          this.addMeasurementTooltipToLayer(this._layer);
      },
      _onDrag() {
        this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, this._layer);
      },
      _initPinning() {
        let t = this._layer;
        t.off("pm:dragstart", this._onPinnedMarkerDragStart, this),
          t.on("pm:dragstart", this._onPinnedMarkerDragStart, this);
      },
      _disablePinning() {
        this._layer.off("pm:dragstart", this._onPinnedMarkerDragStart, this);
      },
      _initSnappableMarkers() {
        let t = this._layer;
        (this.options.snapDistance = this.options.snapDistance || 30),
          (this.options.snapSegment =
            this.options.snapSegment === void 0
              ? !0
              : this.options.snapSegment),
          t.off("pm:drag", this._handleSnapping, this),
          t.on("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.on("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this),
          t.on("pm:dragstart", this._unsnap, this);
      },
      _disableSnapping() {
        let t = this._layer;
        t.off("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this);
      },
    }));
  var It = Q(vt()),
    wh = {
      filterMarkerGroup() {
        (this.markerCache = []),
          this.createCache(),
          this._layer.on("pm:edit", this.createCache, this),
          this.applyLimitFilters({}),
          this.throttledApplyLimitFilters ||
            (this.throttledApplyLimitFilters = L.Util.throttle(
              this.applyLimitFilters,
              100,
              this
            )),
          this._layer.on("pm:disable", this._removeMarkerLimitEvents, this),
          this._layer.on("remove", this._removeMarkerLimitEvents, this),
          this.options.limitMarkersToCount > -1 &&
            (this._layer.on("pm:vertexremoved", this._initMarkers, this),
            this._map.on("mousemove", this.throttledApplyLimitFilters, this)),
          this.options.limitMarkersToClick &&
            ((this.isClicked = !1),
            this._layer.on("click", this.handleClickFlag, this)),
          (this.options.limitMarkersToViewport ||
            this.options.limitMarkersToZoom) &&
            this._map.on("moveend", this.applyLimitFilters, this);
      },
      _removeMarkerLimitEvents() {
        this._map.off("mousemove", this.applyLimitFilters, this),
          this._map.off("mousemove", this.throttledApplyLimitFilters, this),
          this._layer.off("pm:edit", this.createCache, this),
          this._layer.off("pm:disable", this._removeMarkerLimitEvents, this),
          this._layer.off("pm:vertexremoved", this._initMarkers, this),
          this._layer.off("click", this.handleClickFlag, this);
      },
      createCache() {
        let t = [...this._markerGroup.getLayers(), ...this.markerCache];
        this.markerCache = t.filter(
          (e, i, r) => e instanceof L.Marker && r.indexOf(e) === i
        );
      },
      _removeFromCache(t) {
        let e = this.markerCache.indexOf(t);
        e > -1 && this.markerCache.splice(e, 1);
      },
      renderLimits(t) {
        this.markerCache.forEach((e) => {
          t.includes(e)
            ? this._markerGroup.addLayer(e)
            : this._markerGroup.removeLayer(e);
        });
      },
      applyLimitFilters({ latlng: t = { lat: 0, lng: 0 } }) {
        if (this._preventRenderMarkers) return;
        let e = this._filterClosestMarkers(t),
          i = this._filterClosestGlobally(e, t),
          r = this._filterViewportMarkers(),
          n = this._filterMarkersInZoom(),
          a = this._filterMarkersOnClick(),
          s = [e, i, r, n, a].reduce((o, l) => o.filter((u) => l.includes(u)));
        this.renderLimits(s);
      },
      _filterMarkersOnClick() {
        let t = [...this.markerCache];
        return this.options.limitMarkersToClick ? (this.isClicked ? t : []) : t;
      },
      _filterMarkersInZoom() {
        let t = [...this.markerCache],
          e = this._map.getZoom(),
          i = this.options.limitMarkersToZoom;
        return e >= i ? t : [];
      },
      _filterViewportMarkers() {
        let t = [...this.markerCache],
          e = this._map.getBounds(),
          i = this.options.limitMarkersToViewport;
        return t.filter((r) => (i ? e.contains(r.getLatLng()) : !0));
      },
      _filterClosestMarkers(t) {
        let e = [...this.markerCache],
          i = this.options.limitMarkersToCount;
        return i === -1
          ? e
          : (e.sort((r, n) => {
              let a = r._latlng.distanceTo(t),
                s = n._latlng.distanceTo(t);
              return a - s;
            }),
            e.filter((r, n) => (i > -1 ? n < i : !0)));
      },
      _preventRenderMarkers: !1,
      _preventRenderingMarkers(t) {
        this._preventRenderMarkers = !!t;
      },
      _filterClosestGlobally(t, e) {
        return this._map.pm.globalOptions.limitMarkersCountGlobally
          ? this._map.pm._areMarkersClosestGlobally(t, e)
          : t;
      },
      handleClickFlag(t) {
        (this.isClicked = !this.isClicked), this.applyLimitFilters(t);
      },
    },
    Sh = wh;
  (et.Line = et.extend({
    includes: [Sh, ri],
    _shape: "Line",
    initialize(t) {
      (this._layer = t), (this._enabled = !1), this.initMeasurement();
    },
    enable(t) {
      var i;
      if (
        (L.Util.setOptions(this, t), (this._map = this._layer._map), !this._map)
      )
        return;
      if (!this.options.allowEditing) {
        this.disable();
        return;
      }
      this.enabled() && this.disable(),
        (this._enabled = !0),
        this._initMarkers(),
        this.applyOptions(),
        this._layer.on("remove", this.disable, this);
      let e = !this.options.allowSelfIntersection || this._isCollisionActive();
      if (
        (e &&
          this._layer.on(
            "pm:vertexremoved",
            this._handleSelfIntersectionOnVertexRemoval,
            this
          ),
        e
          ? (this._layer.options.color !== "#f00000ff"
              ? ((this.cachedColor = this._layer.options.color),
                (this.isRed = !1))
              : (this.isRed = !0),
            this._handleLayerStyle())
          : (this.cachedColor = void 0),
        this.options.addVertexOnClick && !(this._layer instanceof L.Rectangle))
      ) {
        let r = {
          pmIgnore: !0,
          stroke: !0,
          fill: !1,
          weight:
            (((i = this._layer.options) == null ? void 0 : i.weight) || 0) + 2,
          color: "transparent",
        };
        this._layer instanceof L.Polygon
          ? (this._outlineLayer = L.polygon(this._layer.getLatLngs(), r))
          : this._layer instanceof L.Polyline &&
            (this._outlineLayer = L.polyline(this._layer.getLatLngs(), r)),
          this._outlineLayer.addTo(this._map),
          this._outlineLayer.on("click", this._insertVertex, this),
          (this._outlineLayer._pmTempLayer = !0),
          this._layer.getTooltip() &&
            this._outlineLayer.bindTooltip(
              this._layer.getTooltip().getContent(),
              this._layer.getTooltip().options
            );
      } else
        (this._outlineLayer = L.polyline([], {
          pmIgnore: !0,
          stroke: !1,
          fill: !1,
        })),
          (this._outlineLayer._pmTempLayer = !0);
      this._fireEnable();
    },
    disable() {
      if (!this.enabled() || this._dragging) return;
      (this._enabled = !1),
        this._markerGroup.clearLayers(),
        this._markerGroup.removeFrom(this._map),
        this._outlineLayer.removeFrom(this._map),
        this._layer.off("remove", this.disable, this),
        (!this.options.allowSelfIntersection || this._isCollisionActive()) &&
          this._layer.off(
            "pm:vertexremoved",
            this._handleSelfIntersectionOnVertexRemoval,
            this
          );
      let t = this._layer._path
        ? this._layer._path
        : this._layer._renderer._container;
      L.DomUtil.removeClass(t, "leaflet-pm-draggable"),
        this._layerEdited && this._fireUpdate(),
        (this._layerEdited = !1),
        this._fireDisable();
    },
    enabled() {
      return this._enabled;
    },
    toggleEdit(t) {
      return this.enabled() ? this.disable() : this.enable(t), this.enabled();
    },
    applyOptions() {
      this.initMeasurement(),
        this.options.pinning ? this._initPinning() : this._disablePinning(),
        this.options.snappable
          ? this._initSnappableMarkers()
          : this._disableSnapping(),
        this.options.showSnapGuides || this._cleanupSnapGuides();
    },
    _initMarkers() {
      let t = this._map,
        e = this._layer.getLatLngs();
      this._markerGroup && this._markerGroup.clearLayers(),
        (this._markerGroup = new L.FeatureGroup()),
        (this._markerGroup._pmTempLayer = !0),
        this._initSnapGuides(this._markerGroup);
      let i = (r) => {
        if (Array.isArray(r[0])) return r.map(i, this);
        let n = r.map(this._createMarker, this);
        return (
          this.options.hideMiddleMarkers !== !0 &&
            r.map((a, s) => {
              let o = this.isPolygon() ? (s + 1) % r.length : s + 1;
              return this._createMiddleMarker(n[s], n[o]);
            }),
          n
        );
      };
      (this._markers = i(e)),
        this.filterMarkerGroup(),
        t.addLayer(this._markerGroup);
    },
    _createMarker(t) {
      let e = new L.Marker(t, {
        draggable: !0,
        icon: L.divIcon({ className: "marker-icon" }),
      });
      return (
        this._setPane(e, "vertexPane"),
        (e._pmTempLayer = !0),
        this.options.rotate
          ? (e.on("dragstart", this._onRotateStart, this),
            e.on("drag", this._onRotate, this),
            e.on("dragend", this._onRotateEnd, this))
          : (e.on("click", this._onVertexClick, this),
            e.on("dragstart", this._onMarkerDragStart, this),
            e.on("move", this._onMarkerDrag, this),
            e.on("dragend", this._onMarkerDragEnd, this),
            this.options.preventMarkerRemoval ||
              e.on(this.options.removeVertexOn, this._removeMarker, this)),
        this._markerGroup.addLayer(e),
        e
      );
    },
    _createMiddleMarker(t, e) {
      if (!t || !e) return !1;
      let i = L.PM.Utils.calcMiddleLatLng(
          this._map,
          t.getLatLng(),
          e.getLatLng()
        ),
        r = this._createMarker(i),
        n = L.divIcon({ className: "marker-icon marker-icon-middle" });
      return (
        r.setIcon(n),
        (r.leftM = t),
        (r.rightM = e),
        (t._middleMarkerNext = r),
        (e._middleMarkerPrev = r),
        r.on(this.options.addVertexOn, this._onMiddleMarkerClick, this),
        r.on("movestart", this._onMiddleMarkerMoveStart, this),
        r
      );
    },
    _onMiddleMarkerClick(t) {
      let e = t.target;
      if (!this._vertexValidation("add", t)) return;
      let i = L.divIcon({ className: "marker-icon" });
      e.setIcon(i), this._addMarker(e, e.leftM, e.rightM);
    },
    _onMiddleMarkerMoveStart(t) {
      let e = t.target;
      if (
        (e.on("moveend", this._onMiddleMarkerMoveEnd, this),
        !this._vertexValidation("add", t))
      ) {
        e.on("move", this._onMiddleMarkerMovePrevent, this);
        return;
      }
      (e._dragging = !0), this._addMarker(e, e.leftM, e.rightM);
    },
    _onMiddleMarkerMovePrevent(t) {
      let e = t.target;
      this._vertexValidationDrag(e);
    },
    _onMiddleMarkerMoveEnd(t) {
      let e = t.target;
      if (
        (e.off("move", this._onMiddleMarkerMovePrevent, this),
        e.off("moveend", this._onMiddleMarkerMoveEnd, this),
        !this._vertexValidationDragEnd(e))
      )
        return;
      let i = L.divIcon({ className: "marker-icon" });
      e.setIcon(i),
        setTimeout(() => {
          delete e._dragging;
        }, 100);
    },
    _addMarker(t, e, i) {
      t.off("movestart", this._onMiddleMarkerMoveStart, this),
        t.off(this.options.addVertexOn, this._onMiddleMarkerClick, this);
      let r = t.getLatLng(),
        n = this._layer._latlngs;
      delete t.leftM, delete t.rightM;
      let {
          indexPath: a,
          index: s,
          parentPath: o,
        } = L.PM.Utils.findDeepMarkerIndex(this._markers, e),
        l = a.length > 1 ? (0, It.default)(n, o) : n,
        u = a.length > 1 ? (0, It.default)(this._markers, o) : this._markers;
      l.splice(s + 1, 0, r),
        u.splice(s + 1, 0, t),
        this._layer.setLatLngs(n),
        this._outlineLayer.setLatLngs(n),
        this.options.hideMiddleMarkers !== !0 &&
          (this._createMiddleMarker(e, t), this._createMiddleMarker(t, i)),
        this._fireEdit(),
        (this._layerEdited = !0),
        this._fireChange(this._layer.getLatLngs(), "Edit"),
        this._fireVertexAdded(
          t,
          L.PM.Utils.findDeepMarkerIndex(this._markers, t).indexPath,
          r
        ),
        this.options.snappable && this._initSnappableMarkers(),
        this.options.pinning && this._initPinning();
    },
    _insertVertex(t) {
      Ki(this._map, [t.latlng], this._layer),
        this._layer.setLatLngs(this._layer.getLatLngs()),
        this._outlineLayer.setLatLngs(this._layer.getLatLngs()),
        this._initMarkers(),
        this.applyOptions();
      let e = this._markerGroup
        .getLayers()
        .find((i) => i instanceof L.Marker && i.getLatLng().equals(t.latlng));
      this._fireVertexAdded(
        e,
        L.PM.Utils.findDeepMarkerIndex(this._markers, e).indexPath,
        t.latlng
      );
    },
    hasSelfIntersection() {
      return ke(this._layer.toGeoJSON(15)).features.length > 0;
    },
    _handleSelfIntersectionOnVertexRemoval() {
      let t = this._handleLayerStyle(!0),
        e = this.checkCollision(this._layer, this._layer);
      (t || !e) &&
        (this._layer.setLatLngs(this._coordsBeforeEdit),
        this._outlineLayer.setLatLngs(this._coordsBeforeEdit),
        (this._coordsBeforeEdit = null),
        this._initMarkers(),
        e ||
          (t
            ? this._setColorOfCollisionLayer(this._layer, !1)
            : setTimeout(() => {
                this._setColorOfCollisionLayer(this._layer, !1);
              }, 200)),
        this._fireLayerReset());
    },
    _handleLayerStyle(t) {
      let e = this._layer,
        i,
        r;
      if (
        (this.options.allowSelfIntersection
          ? (i = !1)
          : ((r = ke(this._layer.toGeoJSON(15))), (i = r.features.length > 0)),
        i)
      ) {
        if (
          (!this.options.allowSelfIntersection &&
            this.options.allowSelfIntersectionEdit &&
            this._updateDisabledMarkerStyle(this._markers, !0),
          this.isRed)
        )
          return i;
        t
          ? this._flashLayer()
          : (e.setStyle({ color: "#f00000ff" }), (this.isRed = !0)),
          this._fireIntersect(r);
      } else
        e.setStyle({ color: this.cachedColor }),
          (this.isRed = !1),
          !this.options.allowSelfIntersection &&
            this.options.allowSelfIntersectionEdit &&
            this._updateDisabledMarkerStyle(this._markers, !1);
      return i;
    },
    _flashLayer() {
      this.cachedColor || (this.cachedColor = this._layer.options.color),
        this._layer.setStyle({ color: "#f00000ff" }),
        (this.isRed = !0),
        window.setTimeout(() => {
          this._layer.setStyle({ color: this.cachedColor }), (this.isRed = !1);
        }, 200);
    },
    _updateDisabledMarkerStyle(t = [], e) {
      t.forEach((i) => {
        Array.isArray(i)
          ? this._updateDisabledMarkerStyle(i, e)
          : i._icon &&
            (e && !this._checkMarkerAllowedToDrag(i)
              ? L.DomUtil.addClass(i._icon, "vertexmarker-disabled")
              : L.DomUtil.removeClass(i._icon, "vertexmarker-disabled"));
      });
    },
    _removeMarker(t) {
      let e = t.target;
      if (!this._vertexValidation("remove", t)) return;
      (!this.options.allowSelfIntersection || this._isCollisionActive()) &&
        (this._coordsBeforeEdit = gt(this._layer, this._layer.getLatLngs()));
      let i = this._layer.getLatLngs(),
        {
          indexPath: r,
          index: n,
          parentPath: a,
        } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
      if (!r) return;
      let s = r.length > 1 ? (0, It.default)(i, a) : i,
        o = r.length > 1 ? (0, It.default)(this._markers, a) : this._markers;
      if (
        !this.options.removeLayerBelowMinVertexCount &&
        (s.length <= 2 || (this.isPolygon() && s.length <= 3))
      ) {
        this._flashLayer();
        return;
      }
      s.splice(n, 1),
        this._layer.setLatLngs(i),
        this._outlineLayer.setLatLngs(i),
        this.isPolygon() && s.length <= 2 && s.splice(0, s.length);
      let l = !1;
      if (
        (s.length <= 1 &&
          (s.splice(0, s.length),
          a.length > 1 && r.length > 1 && (i = Xe(i)),
          this._layer.setLatLngs(i),
          this._outlineLayer.setLatLngs(i),
          this._initMarkers(),
          (l = !0)),
        Ji(i) ||
          (this._layer.remove(), this._map.removeLayer(this._markerGroup)),
        (i = Xe(i)),
        this._layer.setLatLngs(i),
        this._outlineLayer.setLatLngs(i),
        (this._markers = Xe(this._markers)),
        !l &&
          ((o =
            r.length > 1 ? (0, It.default)(this._markers, a) : this._markers),
          e._middleMarkerPrev &&
            (this._markerGroup.removeLayer(e._middleMarkerPrev),
            this._removeFromCache(e._middleMarkerPrev)),
          e._middleMarkerNext &&
            (this._markerGroup.removeLayer(e._middleMarkerNext),
            this._removeFromCache(e._middleMarkerNext)),
          this._markerGroup.removeLayer(e),
          this._removeFromCache(e),
          o))
      ) {
        let u, p;
        if (
          (this.isPolygon()
            ? ((u = (n + 1) % o.length), (p = (n + (o.length - 1)) % o.length))
            : ((p = n - 1 < 0 ? void 0 : n - 1),
              (u = n + 1 >= o.length ? void 0 : n + 1)),
          u !== p)
        ) {
          let c = o[p],
            b = o[u];
          this.options.hideMiddleMarkers !== !0 &&
            this._createMiddleMarker(c, b);
        }
        o.splice(n, 1);
      }
      this._fireEdit(),
        (this._layerEdited = !0),
        this._fireVertexRemoved(e, r),
        this._fireChange(this._layer.getLatLngs(), "Edit");
    },
    updatePolygonCoordsFromMarkerDrag(t) {
      let e = this._layer.getLatLngs(),
        i = t.getLatLng(),
        {
          indexPath: r,
          index: n,
          parentPath: a,
        } = L.PM.Utils.findDeepMarkerIndex(this._markers, t);
      (r.length > 1 ? (0, It.default)(e, a) : e).splice(n, 1, i),
        this._layer.setLatLngs(e),
        this._outlineLayer.setLatLngs(e);
    },
    _getNeighborMarkers(t) {
      let {
          indexPath: e,
          index: i,
          parentPath: r,
        } = L.PM.Utils.findDeepMarkerIndex(this._markers, t),
        n = e.length > 1 ? (0, It.default)(this._markers, r) : this._markers,
        a = (i + 1) % n.length,
        s = (i + (n.length - 1)) % n.length,
        o = n[s],
        l = n[a];
      return { prevMarker: o, nextMarker: l };
    },
    _checkMarkerAllowedToDrag(t) {
      let { prevMarker: e, nextMarker: i } = this._getNeighborMarkers(t),
        r = L.polyline([e.getLatLng(), t.getLatLng()]),
        n = L.polyline([t.getLatLng(), i.getLatLng()]),
        a = wt(this._layer.toGeoJSON(15), r.toGeoJSON(15)).features.length,
        s = wt(this._layer.toGeoJSON(15), n.toGeoJSON(15)).features.length;
      return (
        t.getLatLng() === this._markers[0][0].getLatLng()
          ? (s += 1)
          : t.getLatLng() ===
              this._markers[0][this._markers[0].length - 1].getLatLng() &&
            (a += 1),
        !(a <= 2 && s <= 2)
      );
    },
    _onMarkerDragStart(t) {
      let e = t.target;
      if (
        (this.cachedColor || (this.cachedColor = this._layer.options.color),
        !this._vertexValidation("move", t))
      )
        return;
      let {
        indexPath: i,
        index: r,
        parentPath: n,
      } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
      this._fireMarkerDragStart(t, i),
        (!this.options.allowSelfIntersection || this._isCollisionActive()) &&
          (this._coordsBeforeEdit = gt(this._layer, this._layer.getLatLngs())),
        !this.options.allowSelfIntersection &&
        this.options.allowSelfIntersectionEdit &&
        this.hasSelfIntersection()
          ? (this._markerAllowedToDrag = this._checkMarkerAllowedToDrag(e))
          : (this._markerAllowedToDrag = null),
        this._addSnapGuidesWhileEditing(e, i, r, n);
    },
    _onMarkerDrag(t) {
      let e = t.target;
      if (!this._vertexValidationDrag(e)) return;
      let {
        indexPath: i,
        index: r,
        parentPath: n,
      } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
      if (!i) return;
      if (
        !this.options.allowSelfIntersection &&
        this.options.allowSelfIntersectionEdit &&
        this.hasSelfIntersection() &&
        this._markerAllowedToDrag === !1
      ) {
        this._layer.setLatLngs(this._coordsBeforeEdit),
          this._outlineLayer.setLatLngs(this._coordsBeforeEdit),
          this._initMarkers(),
          this._handleLayerStyle(),
          this._fireLayerReset();
        return;
      }
      this.updatePolygonCoordsFromMarkerDrag(e);
      let a = i.length > 1 ? (0, It.default)(this._markers, n) : this._markers,
        s = (r + 1) % a.length,
        o = (r + (a.length - 1)) % a.length,
        l = e.getLatLng(),
        u = a[o].getLatLng(),
        p = a[s].getLatLng();
      if (e._middleMarkerNext) {
        let c = L.PM.Utils.calcMiddleLatLng(this._map, l, p);
        e._middleMarkerNext.setLatLng(c);
      }
      if (e._middleMarkerPrev) {
        let c = L.PM.Utils.calcMiddleLatLng(this._map, l, u);
        e._middleMarkerPrev.setLatLng(c);
      }
      if (
        (this.options.allowSelfIntersection || this._handleLayerStyle(),
        this._calcMeasurement(this._layer),
        this.measurements)
      ) {
        let c = this._map.distance(l, u),
          b = this._map.distance(l, p);
        delete this.measurements.segmentdistance,
          (this.isPolygon() || r !== 0) &&
            (this.measurements.segmentdistanceBefore = c),
          (this.isPolygon() || r !== a.length - 1) &&
            (this.measurements.segmentdistanceAfter = b);
      }
      this.checkCollision(this._layer, this._layer),
        this.showMeasurementTooltip(this._layer, e),
        this._fireMarkerDrag(t, i),
        this._fireChange(this._layer.getLatLngs(), "Edit");
    },
    _onMarkerDragEnd(t) {
      let e = t.target;
      if (!this._vertexValidationDragEnd(e)) return;
      this._cleanupSnapGuides();
      let { indexPath: i } = L.PM.Utils.findDeepMarkerIndex(this._markers, e),
        r = this.hasSelfIntersection();
      r &&
        this.options.allowSelfIntersectionEdit &&
        this._markerAllowedToDrag &&
        (r = !1);
      let n = !this.options.allowSelfIntersection && r;
      if (
        (this._fireMarkerDragEnd(t, i, n),
        n || !this.checkCollision(this._layer, this._layer))
      ) {
        this._layer.setLatLngs(this._coordsBeforeEdit),
          this._outlineLayer.setLatLngs(this._coordsBeforeEdit),
          (this._coordsBeforeEdit = null),
          this._initMarkers(),
          this.options.snappable && this._initSnappableMarkers(),
          this._isCollisionActive()
            ? this._setColorOfCollisionLayer(this._layer, !1)
            : this._handleLayerStyle(),
          this._fireLayerReset(t, i);
        return;
      }
      !this.options.allowSelfIntersection &&
        this.options.allowSelfIntersectionEdit &&
        this._handleLayerStyle(),
        this._fireEdit(),
        this.addMeasurementTooltipToLayer(this._layer),
        (this._layerEdited = !0),
        this._fireChange(this._layer.getLatLngs(), "Edit");
    },
    _onVertexClick(t) {
      let e = t.target;
      if (e._dragging) return;
      let { indexPath: i } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
      this._fireVertexClick(t, i);
    },
  })),
    (et.Polygon = et.Line.extend({
      _shape: "Polygon",
      _checkMarkerAllowedToDrag(t) {
        let { prevMarker: e, nextMarker: i } = this._getNeighborMarkers(t),
          r = L.polyline([e.getLatLng(), t.getLatLng()]),
          n = L.polyline([t.getLatLng(), i.getLatLng()]),
          a = wt(this._layer.toGeoJSON(15), r.toGeoJSON(15)).features.length,
          s = wt(this._layer.toGeoJSON(15), n.toGeoJSON(15)).features.length;
        return !(a <= 2 && s <= 2);
      },
    })),
    (et.Rectangle = et.Polygon.extend({
      _shape: "Rectangle",
      _initMarkers() {
        let t = this._map,
          e = this._findCorners();
        this._markerGroup && this._markerGroup.clearLayers(),
          (this._markerGroup = new L.FeatureGroup()),
          (this._markerGroup._pmTempLayer = !0),
          t.addLayer(this._markerGroup),
          (this._markers = []),
          (this._markers[0] = e.map(this._createMarker, this)),
          ([this._cornerMarkers] = this._markers),
          this._layer.getLatLngs()[0].forEach((i, r) => {
            let n = this._cornerMarkers.find((a) => a._index === r);
            n && n.setLatLng(i);
          });
      },
      applyOptions() {
        this._initMarkers(),
          this.initMeasurement(),
          this.options.pinning ? this._initPinning() : this._disablePinning(),
          this.options.snappable
            ? this._initSnappableMarkers()
            : this._disableSnapping(),
          this._addMarkerEvents();
      },
      _createMarker(t, e) {
        let i = new L.Marker(t, {
          draggable: !0,
          icon: L.divIcon({ className: "marker-icon" }),
        });
        return (
          this._setPane(i, "vertexPane"),
          (i._origLatLng = t),
          (i._index = e),
          (i._pmTempLayer = !0),
          i.on("click", this._onVertexClick, this),
          this._markerGroup.addLayer(i),
          i
        );
      },
      _addMarkerEvents() {
        this._markers[0].forEach((t) => {
          this.options.scale
            ? (t.on("dragstart", this._onScaleStart, this),
              t.on("drag", this._onScale, this),
              t.on("dragend", this._onScaleEnd, this))
            : (t.on("dragstart", this._onMarkerDragStart, this),
              t.on("drag", this._onMarkerDrag, this),
              t.on("dragend", this._onMarkerDragEnd, this)),
            this.options.preventMarkerRemoval ||
              t.on("contextmenu", this._removeMarker, this);
        });
      },
      _removeMarker() {
        return null;
      },
      _onMarkerDragStart(t) {
        if (!this._vertexValidation("move", t)) return;
        this._coordsBeforeEdit = gt(this._layer, this._layer.getLatLngs());
        let e = t.target,
          i = this._cornerMarkers;
        (e._oppositeCornerLatLng = i
          .find((n) => n._index === (e._index + 2) % 4)
          .getLatLng()),
          (e._snapped = !1);
        let { indexPath: r } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
        this._fireMarkerDragStart(t, r);
      },
      _onMarkerDrag(t) {
        let e = t.target;
        if (!this._vertexValidationDrag(e) || e._index === void 0) return;
        this._adjustRectangleForMarkerMove(e),
          this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, e);
        let { indexPath: i } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
        this.checkCollision(this._layer, this._layer),
          this._fireMarkerDrag(t, i),
          this._fireChange(this._layer.getLatLngs(), "Edit");
      },
      _onMarkerDragEnd(t) {
        let e = t.target;
        if (!this._vertexValidationDragEnd(e)) return;
        if (!this.checkCollision(this._layer, this._layer)) {
          this._layer.setLatLngs(this._coordsBeforeEdit),
            (this._coordsBeforeEdit = null),
            this._setColorOfCollisionLayer(this._layer, !1),
            this._fireLayerReset(),
            this.applyOptions();
          return;
        }
        this._cornerMarkers.forEach((r) => {
          delete r._oppositeCornerLatLng;
        });
        let { indexPath: i } = L.PM.Utils.findDeepMarkerIndex(this._markers, e);
        this._fireMarkerDragEnd(t, i),
          this._fireEdit(),
          (this._layerEdited = !0),
          this._fireChange(this._layer.getLatLngs(), "Edit"),
          this.addMeasurementTooltipToLayer(this._layer);
      },
      _adjustRectangleForMarkerMove(t) {
        L.extend(t._origLatLng, t._latlng);
        let e = L.PM.Utils._getRotatedRectangle(
          t.getLatLng(),
          t._oppositeCornerLatLng,
          this.getAngle(),
          this._map
        );
        this._layer.setLatLngs(e),
          this._adjustAllMarkers(t),
          this._layer.redraw();
      },
      _adjustAllMarkers(t) {
        let e = this._layer.getLatLngs()[0];
        if (e && e.length !== 4 && e.length > 0)
          e.forEach((i, r) => {
            this._cornerMarkers[r].setLatLng(i);
          }),
            this._cornerMarkers.slice(e.length).forEach((i) => {
              i.setLatLng(e[0]);
            });
        else if (!e || !e.length) console.error("The layer has no LatLngs");
        else {
          let i = e.findIndex((r) => t.getLatLng().equals(r));
          i > -1
            ? (this._cornerMarkers[(t._index + 1) % 4].setLatLng(
                e[(i + 1) % 4]
              ),
              this._cornerMarkers[(t._index + 2) % 4].setLatLng(e[(i + 2) % 4]),
              this._cornerMarkers[(t._index + 3) % 4].setLatLng(e[(i + 3) % 4]))
            : this._cornerMarkers.forEach((r) => {
                r.setLatLng(e[r._index]);
              });
        }
      },
      _findCorners() {
        this._angle === void 0 &&
          this.setInitAngle(
            $i(
              this._map,
              this._layer.getLatLngs()[0][0],
              this._layer.getLatLngs()[0][1]
            ) || 0
          );
        let t = this._layer.getLatLngs()[0];
        return L.PM.Utils._getRotatedRectangle(
          t[0],
          t[2],
          this.getAngle(),
          this._map || this
        );
      },
    })),
    (et.CircleMarker = et.extend({
      _shape: "CircleMarker",
      initialize(t) {
        (this._layer = t),
          (this._enabled = !1),
          (this._minRadiusOption = "minRadiusCircleMarker"),
          (this._maxRadiusOption = "maxRadiusCircleMarker"),
          (this._editableOption = "resizeableCircleMarker"),
          this._updateHiddenPolyCircle(),
          this.initMeasurement();
      },
      enable(t = { draggable: !0, snappable: !0 }) {
        if (
          (L.Util.setOptions(this, t),
          this.options.editable &&
            ((this.options.resizeableCircleMarker = this.options.editable),
            delete this.options.editable),
          !this.options.allowEditing || !this._layer._map)
        ) {
          this.disable();
          return;
        }
        (this._map = this._layer._map),
          this.enabled() && this.disable(),
          this.applyOptions(),
          this._layer.on("remove", this.disable, this),
          (this._enabled = !0),
          this._extendingEnable(),
          this._updateHiddenPolyCircle(),
          this._fireEnable();
      },
      _extendingEnable() {
        this._layer.on("pm:dragstart", this._onDragStart, this),
          this._layer.on("pm:drag", this._onMarkerDrag, this),
          this._layer.on("pm:dragend", this._onMarkerDragEnd, this);
      },
      disable() {
        this.dragging() ||
          (this._map || (this._map = this._layer._map),
          this._map &&
            this.enabled() &&
            (this.layerDragEnabled() && this.disableLayerDrag(),
            this.options[this._editableOption]
              ? (this._helperLayers && this._helperLayers.clearLayers(),
                this._map.off("move", this._syncMarkers, this),
                this._outerMarker.off(
                  "drag",
                  this._handleOuterMarkerSnapping,
                  this
                ))
              : this._map.off("move", this._updateHiddenPolyCircle, this),
            this._extendingDisable(),
            this._layer.off("remove", this.disable, this),
            this._layer.off("pm:drag", this._onDrag, this),
            this._layerEdited && this._fireUpdate(),
            (this._layerEdited = !1),
            this._fireDisable(),
            (this._enabled = !1)));
      },
      _extendingDisable() {
        this._layer.off("contextmenu", this._removeMarker, this);
      },
      enabled() {
        return this._enabled;
      },
      toggleEdit(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      applyOptions() {
        this.initMeasurement(),
          !this.options[this._editableOption] && this.options.draggable
            ? this.enableLayerDrag()
            : this.disableLayerDrag(),
          this.options.pinning ? this._initPinning() : this._disablePinning(),
          this.options[this._editableOption]
            ? (this._initMarkers(),
              this._map.on("move", this._syncMarkers, this),
              this.options.snappable
                ? (this._initSnappableMarkers(),
                  this._outerMarker.on(
                    "drag",
                    this._handleOuterMarkerSnapping,
                    this
                  ),
                  this._outerMarker.on("move", this._syncHintLine, this),
                  this._outerMarker.on("move", this._syncCircleRadius, this),
                  this._centerMarker.on("move", this._moveCircle, this))
                : this._disableSnapping())
            : (this.options.draggable && this.enableLayerDrag(),
              this._map.on("move", this._updateHiddenPolyCircle, this),
              this.options.snappable
                ? this._initSnappableMarkersDrag()
                : this._disableSnappingDrag()),
          this._layer.on("pm:drag", this._onDrag, this),
          this._extendingApplyOptions();
      },
      _extendingApplyOptions() {
        this.options.preventMarkerRemoval ||
          this._layer.on("contextmenu", this._removeMarker, this);
      },
      _initMarkers() {
        let t = this._map;
        this._helperLayers && this._helperLayers.clearLayers(),
          (this._helperLayers = new L.FeatureGroup()),
          (this._helperLayers._pmTempLayer = !0),
          this._helperLayers.addTo(t);
        let e = this._layer.getLatLng(),
          i = this._layer._radius,
          r = this._getLatLngOnCircle(e, i);
        (this._centerMarker = this._createCenterMarker(e)),
          (this._outerMarker = this._createOuterMarker(r)),
          (this._markers = [this._centerMarker, this._outerMarker]),
          this._createHintLine(this._centerMarker, this._outerMarker);
      },
      _getLatLngOnCircle(t, e) {
        let i = this._map.project(t),
          r = L.point(i.x + e, i.y);
        return this._map.unproject(r);
      },
      _createHintLine(t, e) {
        let i = t.getLatLng(),
          r = e.getLatLng();
        (this._hintline = L.polyline([i, r], this.options.hintlineStyle)),
          this._setPane(this._hintline, "layerPane"),
          (this._hintline._pmTempLayer = !0),
          this._helperLayers.addLayer(this._hintline);
      },
      _createCenterMarker(t) {
        let e = this._createMarker(t);
        return (
          this.options.draggable
            ? L.DomUtil.addClass(e._icon, "leaflet-pm-draggable")
            : e.dragging.disable(),
          e
        );
      },
      _createOuterMarker(t) {
        let e = this._createMarker(t);
        return e.on("drag", this._resizeCircle, this), e;
      },
      _createMarker(t) {
        let e = new L.Marker(t, {
          draggable: !0,
          icon: L.divIcon({ className: "marker-icon" }),
        });
        return (
          this._setPane(e, "vertexPane"),
          (e._origLatLng = t),
          (e._pmTempLayer = !0),
          e.on("dragstart", this._onMarkerDragStart, this),
          e.on("drag", this._onMarkerDrag, this),
          e.on("dragend", this._onMarkerDragEnd, this),
          e.on("click", this._onVertexClick, this),
          this._helperLayers.addLayer(e),
          e
        );
      },
      _moveCircle(t) {
        if (t.target._cancelDragEventChain) return;
        let e = this._centerMarker.getLatLng();
        this._layer.setLatLng(e);
        let i = this._layer._radius,
          r = this._getLatLngOnCircle(e, i);
        (this._outerMarker._latlng = r),
          this._outerMarker.update(),
          this._syncHintLine(),
          this._updateHiddenPolyCircle(),
          this._fireCenterPlaced("Edit"),
          this._fireChange(this._layer.getLatLng(), "Edit");
      },
      _syncMarkers() {
        let t = this._layer.getLatLng(),
          e = this._layer._radius,
          i = this._getLatLngOnCircle(t, e);
        this._outerMarker.setLatLng(i),
          this._centerMarker.setLatLng(t),
          this._syncHintLine(),
          this._updateHiddenPolyCircle();
      },
      _resizeCircle() {
        this._outerMarker.setLatLng(this._getNewDestinationOfOuterMarker()),
          this._syncHintLine(),
          this._syncCircleRadius(),
          this._calcMeasurement(this._layer),
          this.showMeasurementTooltip(this._layer, this._outerMarker);
      },
      _syncCircleRadius() {
        let t = this._centerMarker.getLatLng(),
          e = this._outerMarker.getLatLng(),
          i = this._distanceCalculation(t, e);
        this.options[this._minRadiusOption] &&
        i < this.options[this._minRadiusOption]
          ? this._layer.setRadius(this.options[this._minRadiusOption])
          : this.options[this._maxRadiusOption] &&
            i > this.options[this._maxRadiusOption]
          ? this._layer.setRadius(this.options[this._maxRadiusOption])
          : this._layer.setRadius(i),
          this._updateHiddenPolyCircle(),
          this._fireChange(this._layer.getLatLng(), "Edit");
      },
      _syncHintLine() {
        let t = this._centerMarker.getLatLng(),
          e = this._outerMarker.getLatLng();
        this._hintline.setLatLngs([t, e]);
      },
      _removeMarker() {
        this.options[this._editableOption] && this.disable(),
          this._layer.remove(),
          this._fireRemove(this._layer),
          this._fireRemove(this._map, this._layer);
      },
      _onDragStart() {
        this._map.pm.Draw.CircleMarker._layerIsDragging = !0;
      },
      _onMarkerDragStart(t) {
        this._vertexValidation("move", t) &&
          ((this._coordsBeforeEdit = {
            latlng: this._layer.getLatLng().clone(),
            radius: this._layer.getRadius(),
          }),
          this._fireMarkerDragStart(t));
      },
      _onMarkerDrag(t) {
        let e = t.target;
        if (e instanceof L.Marker && !this._vertexValidationDrag(e)) return;
        let i = this.checkCollision(this._layer, this._layer);
        this._hintline && this._setColorOfCollisionLayer(this._hintline, !i),
          this._fireMarkerDrag(t);
      },
      _onMarkerDragEnd(t) {
        this._extedingMarkerDragEnd();
        let e = t.target;
        if (this._vertexValidationDragEnd(e)) {
          if (!this.checkCollision(this._layer, this._layer)) {
            this._layer.setLatLng(this._coordsBeforeEdit.latlng),
              this._layer.setRadius(this._coordsBeforeEdit.radius),
              (this._coordsBeforeEdit = null),
              this._setColorOfCollisionLayer(this._layer, !1),
              this._fireLayerReset(),
              this.applyOptions();
            return;
          }
          this.options[this._editableOption] &&
            (this._fireEdit(), (this._layerEdited = !0)),
            this._fireMarkerDragEnd(t),
            this.addMeasurementTooltipToLayer(this._layer);
        }
      },
      _onDrag() {
        this._calcMeasurement(this._layer),
          this.options[this._editableOption]
            ? this.showMeasurementTooltip(this._layer, this._outerMarker)
            : this.showMeasurementTooltip(this._layer, this._layer);
      },
      _initPinning() {
        let t = this._layer;
        t.off("pm:dragstart", this._onPinnedMarkerDragStart, this),
          t.on("pm:dragstart", this._onPinnedMarkerDragStart, this);
      },
      _disablePinning() {
        this._layer.off("pm:dragstart", this._onPinnedMarkerDragStart, this);
      },
      _extedingMarkerDragEnd() {
        this._map.pm.Draw.CircleMarker._layerIsDragging = !1;
      },
      _initSnappableMarkersDrag() {
        let t = this._layer;
        (this.options.snapDistance = this.options.snapDistance || 30),
          (this.options.snapSegment =
            this.options.snapSegment === void 0
              ? !0
              : this.options.snapSegment),
          t.off("pm:drag", this._handleSnapping, this),
          t.on("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.on("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this),
          t.on("pm:dragstart", this._unsnap, this);
      },
      _disableSnappingDrag() {
        let t = this._layer;
        t.off("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this);
      },
      _updateHiddenPolyCircle() {
        let t = this._layer._map || this._map;
        if (t) {
          let e = L.PM.Utils.pxRadiusToMeterRadius(
              this._layer.getRadius(),
              t,
              this._layer.getLatLng()
            ),
            i = L.circle(this._layer.getLatLng(), this._layer.options);
          i.setRadius(e);
          let r = t && t.pm._isCRSSimple();
          this._hiddenPolyCircle
            ? this._hiddenPolyCircle.setLatLngs(
                L.PM.Utils.circleToPolygon(i, 200, !r).getLatLngs()
              )
            : (this._hiddenPolyCircle = L.PM.Utils.circleToPolygon(i, 200, !r)),
            this._hiddenPolyCircle._parentCopy ||
              (this._hiddenPolyCircle._parentCopy = this._layer);
        }
      },
      _getNewDestinationOfOuterMarker() {
        let t = this._centerMarker.getLatLng(),
          e = this._outerMarker.getLatLng(),
          i = this._distanceCalculation(t, e);
        return (
          this.options[this._minRadiusOption] &&
          i < this.options[this._minRadiusOption]
            ? (e = We(this._map, t, e, this._getMinDistanceInMeter(t)))
            : this.options[this._maxRadiusOption] &&
              i > this.options[this._maxRadiusOption] &&
              (e = We(this._map, t, e, this._getMaxDistanceInMeter(t))),
          e
        );
      },
      _handleOuterMarkerSnapping() {
        if (this._outerMarker._snapped) {
          let t = this._centerMarker.getLatLng(),
            e = this._outerMarker.getLatLng(),
            i = this._distanceCalculation(t, e);
          this.options[this._minRadiusOption] &&
          i < this.options[this._minRadiusOption]
            ? this._outerMarker.setLatLng(this._outerMarker._orgLatLng)
            : this.options[this._maxRadiusOption] &&
              i > this.options[this._maxRadiusOption] &&
              this._outerMarker.setLatLng(this._outerMarker._orgLatLng);
        }
        this._outerMarker.setLatLng(this._getNewDestinationOfOuterMarker());
      },
      _distanceCalculation(t, e) {
        return this._map.project(t).distanceTo(this._map.project(e));
      },
      _getMinDistanceInMeter(t) {
        return L.PM.Utils.pxRadiusToMeterRadius(
          this.options[this._minRadiusOption],
          this._map,
          t
        );
      },
      _getMaxDistanceInMeter(t) {
        return L.PM.Utils.pxRadiusToMeterRadius(
          this.options[this._maxRadiusOption],
          this._map,
          t
        );
      },
      _onVertexClick(t) {
        t.target._dragging || this._fireVertexClick(t, void 0);
      },
    })),
    (et.Circle = et.CircleMarker.extend({
      _shape: "Circle",
      initialize(t) {
        (this._layer = t),
          (this._enabled = !1),
          (this._minRadiusOption = "minRadiusCircle"),
          (this._maxRadiusOption = "maxRadiusCircle"),
          (this._editableOption = "resizableCircle"),
          this._updateHiddenPolyCircle();
      },
      enable(t) {
        L.PM.Edit.CircleMarker.prototype.enable.call(this, t || {});
      },
      _extendingEnable() {},
      _extendingDisable() {
        this._layer.off("remove", this.disable, this);
        let t = this._layer._path
          ? this._layer._path
          : this._layer._renderer._container;
        L.DomUtil.removeClass(t, "leaflet-pm-draggable");
      },
      _extendingApplyOptions() {},
      _syncMarkers() {},
      _removeMarker() {},
      _onDragStart() {},
      _extedingMarkerDragEnd() {},
      _updateHiddenPolyCircle() {
        let t = this._map && this._map.pm._isCRSSimple();
        this._hiddenPolyCircle
          ? this._hiddenPolyCircle.setLatLngs(
              L.PM.Utils.circleToPolygon(this._layer, 200, !t).getLatLngs()
            )
          : (this._hiddenPolyCircle = L.PM.Utils.circleToPolygon(
              this._layer,
              200,
              !t
            )),
          this._hiddenPolyCircle._parentCopy ||
            (this._hiddenPolyCircle._parentCopy = this._layer);
      },
      _distanceCalculation(t, e) {
        return this._map.distance(t, e);
      },
      _getMinDistanceInMeter() {
        return this.options[this._minRadiusOption];
      },
      _getMaxDistanceInMeter() {
        return this.options[this._maxRadiusOption];
      },
      _onVertexClick(t) {
        t.target._dragging || this._fireVertexClick(t, void 0);
      },
    })),
    (et.ImageOverlay = et.extend({
      _shape: "ImageOverlay",
      initialize(t) {
        (this._layer = t), (this._enabled = !1);
      },
      toggleEdit(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      enabled() {
        return this._enabled;
      },
      enable(t = { draggable: !0, snappable: !0 }) {
        if (
          (L.Util.setOptions(this, t),
          (this._map = this._layer._map),
          !!this._map)
        ) {
          if (!this.options.allowEditing) {
            this.disable();
            return;
          }
          this.enabled() || this.disable(),
            this.enableLayerDrag(),
            this._layer.on("remove", this.disable, this),
            (this._enabled = !0),
            (this._otherSnapLayers = this._findCorners()),
            this._fireEnable();
        }
      },
      disable() {
        this._dragging ||
          (this._map || (this._map = this._layer._map),
          this.disableLayerDrag(),
          this._layer.off("remove", this.disable, this),
          this.enabled() ||
            (this._layerEdited && this._fireUpdate(),
            (this._layerEdited = !1),
            this._fireDisable()),
          (this._enabled = !1));
      },
      _findCorners() {
        let t = this._layer.getBounds(),
          e = t.getNorthWest(),
          i = t.getNorthEast(),
          r = t.getSouthEast(),
          n = t.getSouthWest();
        return [e, i, r, n];
      },
    })),
    (et.Text = et.extend({
      _shape: "Text",
      initialize(t) {
        (this._layer = t), (this._enabled = !1);
      },
      enable(t) {
        if ((L.Util.setOptions(this, t), !!this.textArea)) {
          if (!this.options.allowEditing || !this._layer._map) {
            this.disable();
            return;
          }
          (this._map = this._layer._map),
            this.enabled() && this.disable(),
            this.applyOptions(),
            (this._safeToCacheDragState = !0),
            this._focusChange(),
            (this.textArea.readOnly = !1),
            this.textArea.classList.remove("pm-disabled"),
            this._layer.on("remove", this.disable, this),
            L.DomEvent.on(this.textArea, "input", this._autoResize, this),
            L.DomEvent.on(this.textArea, "focus", this._focusChange, this),
            L.DomEvent.on(this.textArea, "blur", this._focusChange, this),
            this._layer.on("dblclick", L.DomEvent.stop),
            L.DomEvent.off(
              this.textArea,
              "mousedown",
              this._preventTextSelection
            ),
            (this._enabled = !0),
            this._fireEnable();
        }
      },
      disable() {
        if (!this.enabled()) return;
        this._layer.off("remove", this.disable, this),
          L.DomEvent.off(this.textArea, "input", this._autoResize, this),
          L.DomEvent.off(this.textArea, "focus", this._focusChange, this),
          L.DomEvent.off(this.textArea, "blur", this._focusChange, this),
          L.DomEvent.off(document, "click", this._documentClick, this),
          this._focusChange(),
          (this.textArea.readOnly = !0),
          this.textArea.classList.add("pm-disabled");
        let t = document.activeElement;
        this.textArea.focus(),
          (this.textArea.selectionStart = 0),
          (this.textArea.selectionEnd = 0),
          L.DomEvent.on(this.textArea, "mousedown", this._preventTextSelection),
          t.focus(),
          (this._disableOnBlurActive = !1),
          this._layerEdited && this._fireUpdate(),
          (this._layerEdited = !1),
          this._fireDisable(),
          (this._enabled = !1);
      },
      enabled() {
        return this._enabled;
      },
      toggleEdit(t) {
        this.enabled() ? this.disable() : this.enable(t);
      },
      applyOptions() {
        this.options.snappable
          ? this._initSnappableMarkers()
          : this._disableSnapping();
      },
      _initSnappableMarkers() {
        let t = this._layer;
        (this.options.snapDistance = this.options.snapDistance || 30),
          (this.options.snapSegment =
            this.options.snapSegment === void 0
              ? !0
              : this.options.snapSegment),
          t.off("pm:drag", this._handleSnapping, this),
          t.on("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.on("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this),
          t.on("pm:dragstart", this._unsnap, this);
      },
      _disableSnapping() {
        let t = this._layer;
        t.off("pm:drag", this._handleSnapping, this),
          t.off("pm:dragend", this._cleanupSnapping, this),
          t.off("pm:dragstart", this._unsnap, this);
      },
      _autoResize() {
        (this.textArea.style.height = "1px"),
          (this.textArea.style.width = "1px");
        let t =
            this.textArea.scrollHeight > 21 ? this.textArea.scrollHeight : 21,
          e = this.textArea.scrollWidth > 16 ? this.textArea.scrollWidth : 16;
        (this.textArea.style.height = `${t}px`),
          (this.textArea.style.width = `${e}px`),
          (this._layer.options.text = this.getText());
        let i = this._layer.options.icon.options.iconSize;
        typeof i == "number" && (i = [i, i]);
        let r = this._layer.options.textMarkerCentered
          ? {
              x: this.textArea.clientWidth / 2,
              y: this.textArea.clientHeight / 2,
            }
          : L.point(i).divideBy(2);
        r &&
          this._layer._icon &&
          ((this._layer._icon.style.marginLeft = `-${r.x}px`),
          (this._layer._icon.style.marginTop = `-${r.y}px`)),
          this._fireTextChange(this.getText());
      },
      _disableOnBlur() {
        (this._disableOnBlurActive = !0),
          setTimeout(() => {
            this.enabled() &&
              L.DomEvent.on(document, "click", this._documentClick, this);
          }, 100);
      },
      _documentClick(t) {
        t.target !== this.textArea &&
          (this.disable(),
          !this.getText() && this.options.removeIfEmpty && this.remove());
      },
      _focusChange(t = {}) {
        let e = this._hasFocus;
        (this._hasFocus = t.type === "focus"),
          !e != !this._hasFocus &&
            (this._hasFocus
              ? (this._applyFocus(),
                (this._focusText = this.getText()),
                this._fireTextFocus())
              : (this._removeFocus(),
                this._fireTextBlur(),
                this._focusText !== this.getText() &&
                  (this._fireEdit(), (this._layerEdited = !0))));
      },
      _applyFocus() {
        this.textArea.classList.add("pm-hasfocus"),
          this._map.dragging &&
            (this._safeToCacheDragState &&
              ((this._originalMapDragState = this._map.dragging._enabled),
              (this._safeToCacheDragState = !1)),
            this._map.dragging.disable());
      },
      _removeFocus() {
        this._map.dragging &&
          (this._originalMapDragState && this._map.dragging.enable(),
          (this._safeToCacheDragState = !0)),
          this.textArea.classList.remove("pm-hasfocus");
      },
      focus() {
        if (!this.enabled()) throw new TypeError("Layer is not enabled");
        this.textArea.focus();
      },
      blur() {
        if (!this.enabled()) throw new TypeError("Layer is not enabled");
        this.textArea.blur(), this._disableOnBlurActive && this.disable();
      },
      hasFocus() {
        return this._hasFocus;
      },
      getElement() {
        return this.textArea;
      },
      setText(t) {
        t && (this.textArea.value = t), this._autoResize();
      },
      getText() {
        return this.textArea.value;
      },
      _initTextMarker() {
        if (
          ((this.textArea =
            L.PM.Draw.Text.prototype._createTextArea.call(this)),
          this.options.className)
        ) {
          let e = this.options.className.split(" ");
          this.textArea.classList.add(...e);
        }
        let t = L.PM.Draw.Text.prototype._createTextIcon.call(
          this,
          this.textArea
        );
        this._layer.setIcon(t),
          this._layer.once("add", this._createTextMarker, this);
      },
      _createTextMarker(t = !1) {
        this._layer.off("add", this._createTextMarker, this),
          (this._layer.getElement().tabIndex = -1),
          (this.textArea.wrap = "off"),
          (this.textArea.style.overflow = "hidden"),
          (this.textArea.style.height = L.DomUtil.getStyle(
            this.textArea,
            "font-size"
          )),
          (this.textArea.style.width = "1px"),
          this._layer.options.text && this.setText(this._layer.options.text),
          this._autoResize(),
          t === !0 && (this.enable(), this.focus(), this._disableOnBlur());
      },
      _preventTextSelection(t) {
        t.preventDefault();
      },
    }));
  var sr = function (t, e, i, r, n, a) {
    this._matrix = [t, e, i, r, n, a];
  };
  (sr.init = () => new L.PM.Matrix(1, 0, 0, 1, 0, 0)),
    (sr.prototype = {
      transform(t) {
        return this._transform(t.clone());
      },
      _transform(t) {
        let e = this._matrix,
          { x: i, y: r } = t;
        return (
          (t.x = e[0] * i + e[1] * r + e[4]),
          (t.y = e[2] * i + e[3] * r + e[5]),
          t
        );
      },
      untransform(t) {
        let e = this._matrix;
        return new L.Point(
          (t.x / e[0] - e[4]) / e[0],
          (t.y / e[2] - e[5]) / e[2]
        );
      },
      clone() {
        let t = this._matrix;
        return new L.PM.Matrix(t[0], t[1], t[2], t[3], t[4], t[5]);
      },
      translate(t) {
        if (t === void 0) return new L.Point(this._matrix[4], this._matrix[5]);
        let e, i;
        return (
          typeof t == "number" ? ((e = t), (i = t)) : ((e = t.x), (i = t.y)),
          this._add(1, 0, 0, 1, e, i)
        );
      },
      scale(t, e) {
        if (t === void 0) return new L.Point(this._matrix[0], this._matrix[3]);
        let i, r;
        return (
          (e = e || L.point(0, 0)),
          typeof t == "number" ? ((i = t), (r = t)) : ((i = t.x), (r = t.y)),
          this._add(i, 0, 0, r, e.x, e.y)._add(1, 0, 0, 1, -e.x, -e.y)
        );
      },
      rotate(t, e) {
        let i = Math.cos(t),
          r = Math.sin(t);
        return (
          (e = e || new L.Point(0, 0)),
          this._add(i, r, -r, i, e.x, e.y)._add(1, 0, 0, 1, -e.x, -e.y)
        );
      },
      flip() {
        return (this._matrix[1] *= -1), (this._matrix[2] *= -1), this;
      },
      _add(t, e, i, r, n, a) {
        let s = [[], [], []],
          o = this._matrix,
          l = [
            [o[0], o[2], o[4]],
            [o[1], o[3], o[5]],
            [0, 0, 1],
          ],
          u = [
            [t, i, n],
            [e, r, a],
            [0, 0, 1],
          ],
          p;
        t &&
          t instanceof L.PM.Matrix &&
          ((o = t._matrix),
          (u = [
            [o[0], o[2], o[4]],
            [o[1], o[3], o[5]],
            [0, 0, 1],
          ]));
        for (let c = 0; c < 3; c += 1)
          for (let b = 0; b < 3; b += 1) {
            p = 0;
            for (let x = 0; x < 3; x += 1) p += l[c][x] * u[x][b];
            s[c][b] = p;
          }
        return (
          (this._matrix = [
            s[0][0],
            s[1][0],
            s[0][1],
            s[1][1],
            s[0][2],
            s[1][2],
          ]),
          this
        );
      },
    });
  var Th = sr,
    Ph = {
      calcMiddleLatLng(t, e, i) {
        let r = t.project(e),
          n = t.project(i);
        return t.unproject(r._add(n)._divideBy(2));
      },
      findLayers(t) {
        let e = [];
        return (
          t.eachLayer((i) => {
            (i instanceof L.Polyline ||
              i instanceof L.Marker ||
              i instanceof L.Circle ||
              i instanceof L.CircleMarker ||
              i instanceof L.ImageOverlay) &&
              e.push(i);
          }),
          (e = e.filter((i) => !!i.pm)),
          (e = e.filter((i) => !i._pmTempLayer)),
          (e = e.filter(
            (i) =>
              (!L.PM.optIn && !i.options.pmIgnore) ||
              (L.PM.optIn && i.options.pmIgnore === !1)
          )),
          e
        );
      },
      circleToPolygon(t, e = 60, i = !0) {
        let r = t.getLatLng(),
          n = t.getRadius(),
          a = _n(r, n, e, 0, i),
          s = [];
        for (let o = 0; o < a.length; o += 1) {
          let l = [a[o].lat, a[o].lng];
          s.push(l);
        }
        return L.polygon(s, t.options);
      },
      disablePopup(t) {
        t.getPopup() && ((t._tempPopupCopy = t.getPopup()), t.unbindPopup());
      },
      enablePopup(t) {
        t._tempPopupCopy &&
          (t.bindPopup(t._tempPopupCopy), delete t._tempPopupCopy);
      },
      _fireEvent(t, e, i, r = !1) {
        t.fire(e, i, r);
        let { groups: n } = this.getAllParentGroups(t);
        n.forEach((a) => {
          a.fire(e, i, r);
        });
      },
      getAllParentGroups(t) {
        let e = [],
          i = [],
          r = (n) => {
            for (let a in n._eventParents)
              if (e.indexOf(a) === -1) {
                e.push(a);
                let s = n._eventParents[a];
                i.push(s), r(s);
              }
          };
        return !t._pmLastGroupFetch ||
          !t._pmLastGroupFetch.time ||
          new Date().getTime() - t._pmLastGroupFetch.time > 1e3
          ? (r(t),
            (t._pmLastGroupFetch = {
              time: new Date().getTime(),
              groups: i,
              groupIds: e,
            }),
            { groupIds: e, groups: i })
          : {
              groups: t._pmLastGroupFetch.groups,
              groupIds: t._pmLastGroupFetch.groupIds,
            };
      },
      createGeodesicPolygon: _n,
      getTranslation: N,
      findDeepCoordIndex(t, e, i = !0) {
        let r,
          n = (s) => (o, l) => {
            let u = s.concat(l);
            if (i) {
              if (o.lat && o.lat === e.lat && o.lng === e.lng)
                return (r = u), !0;
            } else if (o.lat && L.latLng(o).equals(e)) return (r = u), !0;
            return Array.isArray(o) && o.some(n(u));
          };
        t.some(n([]));
        let a = {};
        return (
          r &&
            (a = {
              indexPath: r,
              index: r[r.length - 1],
              parentPath: r.slice(0, r.length - 1),
            }),
          a
        );
      },
      findDeepMarkerIndex(t, e) {
        let i,
          r = (a) => (s, o) => {
            let l = a.concat(o);
            return s._leaflet_id === e._leaflet_id
              ? ((i = l), !0)
              : Array.isArray(s) && s.some(r(l));
          };
        t.some(r([]));
        let n = {};
        return (
          i &&
            (n = {
              indexPath: i,
              index: i[i.length - 1],
              parentPath: i.slice(0, i.length - 1),
            }),
          n
        );
      },
      _getIndexFromSegment(t, e) {
        if (e && e.length === 2) {
          let i = this.findDeepCoordIndex(t, e[0]),
            r = this.findDeepCoordIndex(t, e[1]),
            n = Math.max(i.index, r.index);
          return (
            (i.index === 0 || r.index === 0) && n !== 1 && (n += 1),
            {
              indexA: i,
              indexB: r,
              newIndex: n,
              indexPath: i.indexPath,
              parentPath: i.parentPath,
            }
          );
        }
        return null;
      },
      _getRotatedRectangle(t, e, i, r) {
        let n = Ct(r, t),
          a = Ct(r, e),
          s = (i * Math.PI) / 180,
          o = Math.cos(s),
          l = Math.sin(s),
          u = (a.x - n.x) * o + (a.y - n.y) * l,
          p = (a.y - n.y) * o - (a.x - n.x) * l,
          c = u * o + n.x,
          b = u * l + n.y,
          x = -p * l + n.x,
          w = p * o + n.y,
          F = ni(r, n),
          O = ni(r, { x: c, y: b }),
          I = ni(r, a),
          f = ni(r, { x, y: w });
        return [F, O, I, f];
      },
      pxRadiusToMeterRadius(t, e, i) {
        let r = e.project(i),
          n = L.point(r.x + t, r.y);
        return e.distance(e.unproject(n), i);
      },
      getMeasurements(t, e, i = "metric") {
        if (i !== "metric" && i !== "imperial")
          throw new Error("displayFormat needs to be 'metric' or 'imperial'!");
        let r = new (L.Class.extend({ includes: [Yi] }))();
        L.Util.setOptions(r, r.defaultOptions),
          L.Util.setOptions(r, { measurements: { displayFormat: i } });
        let n = r.calcMeasurement(t, e),
          a = {};
        for (let s in n)
          if (
            !(
              s === "segmentdistance" ||
              s === "segmentdistanceBefore" ||
              s === "segmentdistanceAfter"
            )
          ) {
            let o = n[s],
              l = {};
            s === "area" ? (l = r._formatArea(o)) : (l = r._formatDistance(o)),
              (l.baseValueMeter = o),
              (a[s] = l);
          }
        return a;
      },
      moveLayerTo(t, e) {
        if (
          t instanceof L.Circle ||
          t instanceof L.CircleMarker ||
          t instanceof L.Marker
        )
          (e.alt = t.getLatLng().alt), t.setLatLng(e);
        else {
          let i = t.getBounds().getCenter(),
            r = { lat: e.lat - i.lat, lng: e.lng - i.lng };
          L.PM.Utils.moveLayerBy(t, r);
        }
      },
      moveLayerBy(t, e) {
        if (
          ((e = L.latLng(e)),
          t instanceof L.Circle ||
            t instanceof L.CircleMarker ||
            t instanceof L.Marker)
        ) {
          let i = t.getLatLng(),
            r = { lat: i.lat + e.lat, lng: i.lng + e.lng };
          (i.alt || i.alt === 0) && (r.alt = i.alt), t.setLatLng(r);
        } else {
          let i = (r) =>
            r.map((n) => {
              if (Array.isArray(n)) return i(n);
              let a = { lat: n.lat + e.lat, lng: n.lng + e.lng };
              return (n.alt || n.alt === 0) && (a.alt = n.alt), a;
            });
          if (t instanceof L.ImageOverlay) {
            let r = i([
              t.getBounds().getNorthWest(),
              t.getBounds().getSouthEast(),
            ]);
            t.setBounds(r);
          } else {
            let r = i(t.getLatLngs());
            t.setLatLngs(r);
          }
        }
      },
      copyLayer(t) {
        let e;
        return (
          t instanceof L.Rectangle
            ? ((e = L.rectangle(t.getLatLngs(), t.options)),
              e.setLatLngs(t.getLatLngs(), t.options))
            : t instanceof L.Polygon
            ? (e = L.polygon(t.getLatLngs(), t.options))
            : t instanceof L.Polyline
            ? (e = L.polyline(t.getLatLngs(), t.options))
            : t instanceof L.Circle
            ? (e = L.circle(t.getLatLng(), {
                ...t.options,
                radius: t.getRadius(),
              }))
            : t instanceof L.CircleMarker
            ? (e = L.circleMarker(t.getLatLng(), {
                ...t.options,
                radius: t.getRadius(),
              }))
            : t instanceof L.Marker
            ? (e = L.marker(t.getLatLng(), { ...t.options, icon: t.getIcon() }))
            : t instanceof L.ImageOverlay &&
              (e = L.imageOverlay(t._url, t.getBounds(), t.options)),
          e
        );
      },
    },
    Dh = Ph;
  (L.PM = L.PM || {
    version: Us.version,
    Map: hu,
    Toolbar: gu,
    Draw: $,
    Edit: et,
    Utils: Dh,
    Matrix: Th,
    activeLang: "en",
    optIn: !1,
    initialize(t) {
      this.addInitHooks(t);
    },
    setOptIn(t) {
      this.optIn = !!t;
    },
    addInitHooks() {
      function t() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 && (this.pm = new L.PM.Map(this))
            : this.options.pmIgnore || (this.pm = new L.PM.Map(this)),
          this.pm && this.pm.setGlobalOptions({});
      }
      L.Map.addInitHook(t);
      function e() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.LayerGroup(this))
            : this.options.pmIgnore ||
              (this.pm = new L.PM.Edit.LayerGroup(this));
      }
      L.LayerGroup.addInitHook(e);
      function i() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.options.textMarker
                ? ((this.pm = new L.PM.Edit.Text(this)),
                  this.options._textMarkerOverPM || this.pm._initTextMarker(),
                  delete this.options._textMarkerOverPM)
                : (this.pm = new L.PM.Edit.Marker(this)))
            : this.options.pmIgnore ||
              (this.options.textMarker
                ? ((this.pm = new L.PM.Edit.Text(this)),
                  this.options._textMarkerOverPM || this.pm._initTextMarker(),
                  delete this.options._textMarkerOverPM)
                : (this.pm = new L.PM.Edit.Marker(this)));
      }
      L.Marker.addInitHook(i);
      function r() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.CircleMarker(this))
            : this.options.pmIgnore ||
              (this.pm = new L.PM.Edit.CircleMarker(this));
      }
      L.CircleMarker.addInitHook(r);
      function n() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.Line(this))
            : this.options.pmIgnore || (this.pm = new L.PM.Edit.Line(this));
      }
      L.Polyline.addInitHook(n);
      function a() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.Polygon(this))
            : this.options.pmIgnore || (this.pm = new L.PM.Edit.Polygon(this));
      }
      L.Polygon.addInitHook(a);
      function s() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.Rectangle(this))
            : this.options.pmIgnore ||
              (this.pm = new L.PM.Edit.Rectangle(this));
      }
      L.Rectangle.addInitHook(s);
      function o() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.Circle(this))
            : this.options.pmIgnore || (this.pm = new L.PM.Edit.Circle(this));
      }
      L.Circle.addInitHook(o);
      function l() {
        (this.pm = void 0),
          L.PM.optIn
            ? this.options.pmIgnore === !1 &&
              (this.pm = new L.PM.Edit.ImageOverlay(this))
            : this.options.pmIgnore ||
              (this.pm = new L.PM.Edit.ImageOverlay(this));
      }
      L.ImageOverlay.addInitHook(l);
    },
    reInitLayer(t) {
      t instanceof L.LayerGroup &&
        t.eachLayer((e) => {
          this.reInitLayer(e);
        }),
        t.pm ||
          (L.PM.optIn && t.options.pmIgnore !== !1) ||
          t.options.pmIgnore ||
          (t instanceof L.Map
            ? (t.pm = new L.PM.Map(t))
            : t instanceof L.Marker
            ? t.options.textMarker
              ? ((t.pm = new L.PM.Edit.Text(t)),
                t.pm._initTextMarker(),
                t.pm._createTextMarker(!1))
              : (t.pm = new L.PM.Edit.Marker(t))
            : t instanceof L.Circle
            ? (t.pm = new L.PM.Edit.Circle(t))
            : t instanceof L.CircleMarker
            ? (t.pm = new L.PM.Edit.CircleMarker(t))
            : t instanceof L.Rectangle
            ? (t.pm = new L.PM.Edit.Rectangle(t))
            : t instanceof L.Polygon
            ? (t.pm = new L.PM.Edit.Polygon(t))
            : t instanceof L.Polyline
            ? (t.pm = new L.PM.Edit.Line(t))
            : t instanceof L.LayerGroup
            ? (t.pm = new L.PM.Edit.LayerGroup(t))
            : t instanceof L.ImageOverlay &&
              (t.pm = new L.PM.Edit.ImageOverlay(t)));
    },
  }),
    L.version === "1.7.1" &&
      L.Canvas.include({
        _onClick(t) {
          let e = this._map.mouseEventToLayerPoint(t),
            i,
            r;
          for (let n = this._drawFirst; n; n = n.next)
            (i = n.layer),
              i.options.interactive &&
                i._containsPoint(e) &&
                (!(t.type === "click" || t.type === "preclick") ||
                  !this._map._draggableMoved(i)) &&
                (r = i);
          r && (L.DomEvent.fakeStop(t), this._fireEvent([r], t));
        },
      }),
    L.PM.initialize();
})();
const zh = Nh({ __proto__: null, default: Jn }, [Jn]);
export { zh as l };
