/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked motorized circular truss rings segmented into pulsing DMX light arcs rise, tilt, and counter-phase overhead like a precision kinetic chandelier hung in pure blackness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 7; i++) {
        float ringRadius = 0.12 * float(i) * uScale + 0.15;
        float tilt = sin(t + float(i) * 0.5) * uTiltAmp;
        vec2 ringUV = uv;
        ringUV.y -= tilt * 0.1;
        
        float r = length(ringUV);
        float d = abs(r - ringRadius);
        
        float theta = atan(ringUV.y, ringUV.x);
        float segId = floor((theta + 3.14159) / 6.28318 * uSegCount);
        float segHash = fract(sin(segId * 43.12 + float(i)) * 43758.5453);
        float chase = step(0.5, sin(t * uChaseSpeed + segId));
        
        float ringGlow = exp(-d * 60.0) * (chase + 0.2) * (1.0 + audioKick * 1.5);
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.3, 1.0), segHash);
        col += ringCol * ringGlow * uGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
