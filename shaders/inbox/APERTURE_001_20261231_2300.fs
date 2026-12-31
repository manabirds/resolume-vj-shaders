/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision titanium-textured optical shutter blades mechanically expand and retract in unison to reveal a secure darkened center stage.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.9 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 48.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float sector = 6.2831853 / uBlades;
    float a = mod(theta + t, sector) - sector * 0.5;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    float bladeEdge = abs(sin(a * uBlades + r * uScale + audioMod * 2.0));
    float line = bladeEdge / max(fwidth(bladeEdge), 1e-4);
    float centerMask = smoothstep(uOpenAmount, uOpenAmount + 0.05, r);
    vec3 col = vec3(0.7, 0.85, 1.0) * (1.0 - smoothstep(0.0, 0.4, line)) * uGlow * centerMask;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
