/*{ "ISFVSN": "2.0", "DESCRIPTION": "Luminous Voronoi stained-glass cells and faceted shading for immersive full-frame visuals.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
vec2 hash2(vec2 p) {
p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
return fract(sin(p) * 43758.5453);
}
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
vec2 n = floor(uv);
vec2 f = fract(uv);
float md = 8.0;
float md2 = 8.0;
vec2 m = vec2(0.0);
for (int j = -1; j <= 1; j++) {
for (int i = -1; i <= 1; i++) {
vec2 g = vec2(float(i), float(j));
vec2 o = hash2(n + g);
o = 0.5 + 0.5 * sin(t + 6.2831 * o);
vec2 r = g + o - f;
float d = dot(r, r);
if (d < md) {
md2 = md;
md = d;
m = r;
} else if (d < md2) {
md2 = d;
}
}
}
float f1 = sqrt(md);
float f2 = sqrt(md2);
float edge = f2 - f1;
float glow = pow(clamp(1.0 - edge * uEdgeGlow, 0.0, 1.0), 2.0) * (1.0 + audio);
vec3 col = vec3(0.0, 0.6, 1.0) * glow;
col += vec3(1.0, 0.1, 0.8) * (f1 * uFacetDepth);
gl_FragColor = vec4(col, 1.0);
}
