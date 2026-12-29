/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Art Deco architectural line art framing a center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
    float phase = tLoop * 6.2831853;
    float safeMask = smoothstep(uCenterGap, uCenterGap + 0.05, r);
    vec2 suv = uv;
    suv.x = abs(suv.x);
    float steps = max(uStepCount, 2.0);
    float archDist = abs(suv.x + abs(suv.y) - 0.5);
    float archPattern = abs(sin(archDist * steps * 10.0 + phase));
    float fw = max(fwidth(archPattern), 1e-4);
    float lineMask = smoothstep(0.1, 0.0, archPattern / fw);
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float sweep = sin(suv.y * 10.0 - phase * 2.0) * 0.5 + 0.5;
    vec3 col = vec3(0.9, 0.95, 1.0) * lineMask * uGlow;
    col += vec3(0.0, 0.8, 1.0) * lineMask * sweep * (1.0 + audioLow * 2.0);
    col *= safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
