/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sleek stepped Art Deco ziggurat pilasters and crisp angular fan lines frame a wide pitch-black central sanctuary while vertical uplight streaks glide cleanly up terraced edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = abs(uv);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Center Safe Zone Mask
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.1, max(p.x, p.y));
    
    // Stepped Ziggurat Arches
    float steps = 0.0;
    for (float i = 1.0; i <= 12.0; i++) {
        if (i > uStepCount) break;
        float box = max(p.x - (0.2 + i * 0.05), p.y - (0.3 + i * 0.03));
        steps += smoothstep(0.01, 0.0, abs(box));
    }
    
    float uplight = sin(uv.y * 10.0 - t * 4.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.9, 0.95, 1.0) * steps * uGlow * centerMask;
    col += vec3(0.1, 0.8, 0.95) * uplight * steps * 0.5 * (1.0 + audioMod);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
