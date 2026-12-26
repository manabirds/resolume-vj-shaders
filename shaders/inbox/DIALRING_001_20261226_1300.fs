/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric HUD chronograph rings with precise tick marks spin around a pristine circular center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    t *= uDirection;
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    int maxRings = int(uRingCount);
    for (int i = 1; i <= 10; i++) {
        if (float(i) > uRingCount) continue;
        float ringRadius = 0.15 * float(i) + 0.25;
        float dist = abs(r - ringRadius);
        
        float dir = (mod(float(i), 2.0) == 0.0) ? 1.0 : -1.0;
        float ang = theta + t * dir * float(i) * 0.3;
        
        float ticks = abs(sin(ang * uTickDensity));
        float tickMask = smoothstep(0.4, 0.8, ticks);
        
        float ringIntensity = (0.01 / (dist + 0.002)) * tickMask * uGlow;
        ringIntensity *= (1.0 + bass * 0.8);
        
        vec3 ringColor = mix(vec3(0.1, 0.6, 1.0), vec3(0.9, 0.95, 1.0), float(i) / uRingCount);
        if (float(i) == 2.0 || float(i) == 4.0) {
            ringColor = mix(ringColor, vec3(0.0, 0.8, 0.9), high);
        }
        
        col += ringColor * ringIntensity * 0.12;
    }
    
    // Safe zone exclusion
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap, r);
    col *= centerMask;
    
    // Black floor clipping
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
