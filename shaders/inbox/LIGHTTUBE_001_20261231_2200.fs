/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A wall of vertical architectural xenon light tubes glides upward while maintaining a stark center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float tubeId = floor((uv.x + 1.0) * 0.5 * uTubeCount);
    float xCoord = fract((uv.x + 1.0) * 0.5 * uTubeCount) - 0.5;
    
    float centerDist = abs(uv.y);
    float centerMask = smoothstep(uCenterGap * 0.5, uCenterGap * 0.5 + 0.1, centerDist);
    
    float phase = t * uDirection + tubeId * 1.618;
    float yGlide = fract(uv.y * uScale + sin(phase) * 0.5) - 0.5;
    
    float d = abs(xCoord) - 0.04;
    float segDist = abs(yGlide) - uSegLen;
    float tubeSdf = max(d, segDist);
    
    float intensity = 1.0 / (abs(tubeSdf) * 40.0 + 0.5) * uGlow * centerMask;
    intensity *= (1.0 + audioKick * 1.5);
    
    vec3 col = vec3(0.6, 0.85, 1.0) * intensity;
    if (mod(tubeId, 2.0) < 0.5) {
        col = vec3(0.9, 0.95, 1.0) * intensity;
    } else {
        col = vec3(0.2, 0.6, 1.0) * intensity;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
