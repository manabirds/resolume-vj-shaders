/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double-helix strand structure with pseudo-3D depth and audio-reactive rungs.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv;
    float angle = 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    p = rot * p;
    
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    
    float depth1 = cos(p.x * uTwist + t);
    float depth2 = -depth1;
    
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float str1 = uGlow / (d1 + 0.002) * (0.7 + 0.3 * depth1);
    float str2 = uGlow / (d2 + 0.002) * (0.7 + 0.3 * depth2);
    
    float rungs = step(0.85, abs(sin(p.x * uRungFreq + t * 2.0))) * smoothstep(0.3, 0.0, abs(p.y));
    rungs *= (1.0 + audioPulse * 3.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.9, 1.0) * str1;
    col += vec3(0.0, 1.0, 0.5) * str2;
    col += vec3(1.0, 1.0, 1.0) * rungs * 0.8;
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
