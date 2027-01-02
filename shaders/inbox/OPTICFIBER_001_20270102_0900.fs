/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hundreds of hairline glowing optical fiber strands curve gently outward from an unobstructed pitch-black central sanctuary, launching crisp pinpoint sparks toward the screen edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const float PI = 3.14159265;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    if (r > uCenterGap) {
        float fiberId = floor((theta + PI) / (2.0 * PI) * uFiberCount);
        float fiberTheta = (fiberId + 0.5) / uFiberCount * 2.0 * PI - PI;
        
        float dTheta = theta - fiberTheta;
        if (dTheta > PI) dTheta -= 2.0 * PI;
        if (dTheta < -PI) dTheta += 2.0 * PI;
        
        float curlOffset = uTipCurl * sin(r * 5.0 - t * 2.0 + fiberId);
        float distToFiber = abs(dTheta * r + curlOffset);
        
        float strandMask = smoothstep(0.015 * uScale, 0.0, distToFiber);
        
        float pulsePos = fract(r * 3.0 - t * uPulseRate * 0.5 + audioBoost * 0.5);
        float pulse = smoothstep(0.0, 0.1, pulsePos) * (1.0 - smoothstep(0.1, 0.4, pulsePos));
        
        float tipSpark = smoothstep(0.7, 0.72, r) * smoothstep(0.72, 0.7, r);
        tipSpark += step(0.95, fract(r * 12.0 - t * 4.0 + fiberId * 0.3)) * smoothstep(0.5, 0.9, r);
        
        vec3 fiberCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.0, 1.0, 0.6), fract(fiberId * 0.25));
        col += fiberCol * (strandMask * 0.6 + pulse * 1.5 + tipSpark * 3.0) * uGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
