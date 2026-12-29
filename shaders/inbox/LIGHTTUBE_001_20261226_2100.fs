/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An orderly wall of vertical architectural LED light tubes triggers in cascading rhythmic chases, leaving a wide central gap for stage logo projection.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.9 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.2, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.15, 1.0);
    float t = loopProgress * 6.2831853;
    
    if (abs(uv.x) < uCenterGap && abs(uv.y) < uCenterGap * 0.75) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float xScaled = uv.x * uTubeCount;
    float tubeId = floor(xScaled + 0.5);
    float localX = fract(xScaled + 0.5) - 0.5;
    
    float dirFactor = uDirection ? 1.0 : -1.0;
    float audioBump = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float yPhase = uv.y * uScale + t * dirFactor * (1.0 + tubeId * 0.1) + audioBump;
    float seg = abs(fract(yPhase) - 0.5);
    
    float tubeMask = smoothstep(0.15, 0.05, abs(localX));
    float segMask = smoothstep(uSegLen, uSegLen - 0.05, seg);
    
    float intensity = tubeMask * segMask * uGlow;
    
    vec3 iceCyan = vec3(0.1, 0.8, 1.0);
    vec3 silverWhite = vec3(0.9, 0.95, 1.0);
    vec3 sapphire = vec3(0.05, 0.2, 0.8);
    
    vec3 col = mix(sapphire, iceCyan, segMask) * intensity;
    col += silverWhite * intensity * segMask * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
