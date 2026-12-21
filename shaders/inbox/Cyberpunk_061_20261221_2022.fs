/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Ultra-vivid EDM Festival VJ Loop with high-speed 3D perspective neon tunnel and laser fans.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
float r = length(uv);
float ang = atan(uv.y, uv.x);
float tunnel = abs(sin(r * 10.0 - t * 4.0)) / (r + 0.1);
float laser = pow(abs(cos(ang * 4.0 + t)), 20.0) * (1.0 + bass * 2.0);
vec3 col = vec3(0.0, 1.0, 0.8) * tunnel * 0.5 * uGlow;
col += vec3(1.0, 0.0, 0.5) * laser * uGlow;
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}
