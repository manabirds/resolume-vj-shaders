/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical vertical architectural LED light tubes with center logo protection gap.", "CREDIT": "VJ Expert", "CATEGORIES": [ "LIGHTTUBE" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.05 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.2, 1.0);
    float t = loopProgress * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float tubeWidth = 1.0 / uTubeCount;
    float id = floor((uv.x + 0.5) * uTubeCount);
    float localX = fract((uv.x + 0.5) * uTubeCount) - 0.5;
    
    if (abs(uv.y) > uCenterGap) {
        float yDir = sign(uv.y) * uDirection;
        float pos = uv.y * uSegLen * uScale + t * yDir + id * 1.5;
        float wave = sin(pos * 3.14159);
        float seg = smoothstep(0.7, 0.75, abs(wave));
        
        float dist = abs(localX);
        float tubeShape = smoothstep(uGlow, 0.0, dist);
        
        vec3 tubeColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.9, 1.0), sin(id + t) * 0.5 + 0.5);
        tubeColor += vec3(audioKick * 0.8);
        col = tubeColor * seg * tubeShape * (1.0 + audioKick * 1.5);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
