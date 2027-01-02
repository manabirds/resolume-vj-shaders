/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A vertical stack of motorized LED kinetic halo rings modulates its DMX light segments independently, tilting and pulsing in a dynamic tower arrangement. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    const int NUM_RINGS = 7;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - 3.0;
        float ringY = fi * 0.18 + sin(t + float(i)) * uTiltAmp;
        float radius = 0.45 + 0.05 * sin(float(i));
        
        vec2 ringP = uv - vec2(0.0, ringY);
        ringP.y *= (1.0 + uTiltAmp * cos(t * 2.0 + float(i)));
        
        float dist = abs(length(ringP) - radius);
        float ringMask = smoothstep(uGlow, 0.0, dist);
        
        float ang = atan(ringP.y, ringP.x);
        float segId = floor((ang + 3.14159) / 6.2831853 * uSegCount);
        float chase = step(0.5, fract(segId / uSegCount + t * uChaseSpeed * 0.2));
        
        col += vec3(0.0, 0.8, 1.0) * ringMask * chase * (1.0 + 1.5 * audioMod) * (1.0 - abs(fi) * 0.1);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
