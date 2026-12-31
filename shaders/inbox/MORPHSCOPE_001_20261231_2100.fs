/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing CRT vector trace smoothly transitions between circular geometry and a multi-point star perimeter.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioEnv = clamp(audioBass * 0.7 + audioMed * 0.3, 0.0, 1.0) * uAudioGain;
    
    float morphVal = uMorph + 0.2 * sin(t) * audioEnv;
    float baseRadius = 0.32 + 0.05 * cos(theta * uPoints + t);
    float circleRadius = 0.35;
    float targetRadius = mix(circleRadius, baseRadius, morphVal);
    
    float dist = abs(r - targetRadius);
    float trace = 0.003 / (dist + 0.001) * uGlow;
    
    for (int i = 1; i <= 3; i++) {
        float offset = float(i) * 0.015;
        float echoDist = abs(r - (targetRadius - offset));
        trace += (0.0015 / (echoDist + 0.002)) * (1.0 - float(i) * 0.25);
    }
    
    vec3 amber = vec3(1.0, 0.7, 0.28);
    vec3 cyan = vec3(0.13, 0.83, 0.93);
    vec3 col = mix(amber, cyan, 0.5 + 0.5 * sin(theta + t)) * trace;
    
    float edgeFade = smoothstep(uCenterGap, uCenterGap + 0.12, r);
    col *= edgeFade;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
