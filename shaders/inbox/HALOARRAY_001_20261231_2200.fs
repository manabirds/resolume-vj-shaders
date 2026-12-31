/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Motorized kinetic LED rings tilt and rotate in a stacked vertical DMX rig configuration.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 7; i++) {
        float ringId = float(i) - 3.0;
        float yOffset = ringId * 0.22;
        float tilt = sin(t + float(i)) * uTiltAmp;
        
        vec2 ringUv = uv - vec2(0.0, yOffset);
        ringUv.y /= (1.0 + tilt);
        
        float r = length(ringUv);
        float theta = atan(ringUv.y, ringUv.x);
        
        float targetRadius = 0.4 * uScale;
        float ringSdf = abs(r - targetRadius);
        
        float segAngle = fract(theta / 6.2831853 * uSegCount + t * uChaseSpeed);
        float segGlow = smoothstep(0.0, 0.3, segAngle) * smoothstep(0.6, 0.3, segAngle);
        
        float intensity = 1.0 / (ringSdf * 60.0 + 0.5) * segGlow * uGlow;
        intensity *= (1.0 + audioKick * 2.0) / (1.0 + abs(ringId) * 0.2);
        
        vec3 ringColor = mix(vec3(0.1, 0.7, 1.0), vec3(0.9, 0.95, 1.0), segGlow);
        col += ringColor * intensity;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
