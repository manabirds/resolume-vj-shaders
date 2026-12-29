/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested geometric diamond wireframe frames", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398 * uDirection;
    float dist = abs(uv.x) + abs(uv.y) * uAspectSkew;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pattern = abs(sin(dist * uScale - t));
    float wire = smoothstep(0.05, 0.0, pattern) * step(uCenterGap, dist);
    vec3 col = vec3(0.0, 0.9, 1.0) * wire * (1.2 + audioMod * uFlareGain);
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
