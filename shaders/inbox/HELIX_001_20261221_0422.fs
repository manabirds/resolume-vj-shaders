/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double helix strands with pseudo-3D depth and connecting bridges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Diagonal coordinate axis p
    float c = 0.866, s = 0.5;
    mat2 rot = mat2(c, -s, s, c);
    vec2 p = rot * uv;
    
    vec3 col = vec3(0.0);
    
    float phasePos = p.x * uTwist + t;
    float y1 = sin(phasePos);
    float y2 = -y1;
    float depth1 = cos(phasePos);
    float depth2 = -depth1;
    
    float d1 = abs(p.y - y1 * 0.35);
    float d2 = abs(p.y - y2 * 0.35);
    
    float thick1 = uGlow * (1.0 + depth1 * 0.5 + audioBoost * 0.5);
    float thick2 = uGlow * (1.0 + depth2 * 0.5 + audioBoost * 0.5);
    
    float strand1 = smoothstep(thick1, 0.0, d1) * (0.5 + 0.5 * depth1);
    float strand2 = smoothstep(thick2, 0.0, d2) * (0.5 + 0.5 * depth2);
    
    col += vec3(0.0, 0.9, 1.0) * strand1;
    col += vec3(0.2, 1.0, 0.6) * strand2;
    
    // Rung bridges
    float rungCell = fract(p.x * uRungFreq + t);
    if (rungCell < 0.15 && abs(p.y) < abs(y1 * 0.35)) {
        float bridgeDist = abs(p.y - mix(y1 * 0.35, y2 * 0.35, 0.5));
        float bridgeGlow = smoothstep(0.008, 0.0, bridgeDist) * (0.8 + audioBoost);
        col += vec3(0.9, 0.95, 1.0) * bridgeGlow;
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    col = col / (col + vec3(1.0));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
