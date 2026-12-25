/*{ "ISFVSN": "2.0", "CATEGORIES": [ "ECLIPSE" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black hole eclipse accretion disk and corona flare on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    // Black hole core mask
    float core = smoothstep(uRadius, uRadius + 0.02, r);
    
    // Gravitational swirl & accretion disk
    float angle = theta + uSwirl / max(r, 0.05) - t;
    vec2 tVec = vec2(cos(angle), sin(angle));
    float disc = sin(tVec.x * 10.0 + r * 20.0) * 0.5 + 0.5;
    disc *= smoothstep(uRadius, uRadius + 0.1, r) * smoothstep(uRadius + 0.6, uRadius + 0.2, r);
    
    // Corona glow
    float corona = exp(-abs(r - uRadius) * (uCorona - audioPulse * 3.0));
    
    vec3 col = vec3(0.0);
    vec3 plasma = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.8, 0.2), sin(theta * 3.0 + t) * 0.5 + 0.5);
    
    col += plasma * disc * 1.5;
    col += vec3(1.0, 0.9, 0.8) * corona * (1.0 + audioPulse);
    
    // Pure black core cutout
    col *= core;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
