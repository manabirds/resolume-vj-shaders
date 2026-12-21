/*{ "ISFVSN": "2.0", "DESCRIPTION": "Flowing silk and opal marble textures generated via two-stage domain warping for immersive visuals.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
float noise(vec2 p) {
return sin(p.x) * cos(p.y);
}
float fbm(vec2 p) {
float f = 0.0;
f += 0.5 * noise(p); p *= 2.0;
f += 0.25 * noise(p); p *= 2.0;
return f;
}
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
vec2 q = vec2(fbm(uv + t), fbm(uv + vec2(1.0)));
vec2 r = vec2(fbm(uv + uWarpDepth * q + t * 0.5), fbm(uv + q));
float f = fbm(uv + r);
vec3 col = vec3(0.1, 0.2, 0.5) + vec3(0.8, 0.4, 0.9) * f * uSheen;
col += vec3(0.2, 0.8, 1.0) * length(q) * (1.0 + audio);
gl_FragColor = vec4(col, 1.0);
}
