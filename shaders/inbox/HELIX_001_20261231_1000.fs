/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Two luminous intertwined helical strands spiral diagonally across open pitch blackness, bridged by glowing depth-sorted cross-rungs that pulse in sequential wave packets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    // Rotate to diagonal coordinate axis
    mat2 rot = mat2(0.707, -0.707, 0.707, 0.707);
    vec2 p = rot * uv;
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float phase = p.x * uTwist + t * 2.0;
    float y1 = sin(phase);
    float y2 = -y1;
    
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    
    float depth1 = cos(phase);
    float depth2 = cos(phase + 3.14159);
    
    float strand1 = smoothstep(uGlow * (1.0 + depth1 * 0.5), 0.0, d1);
    float strand2 = smoothstep(uGlow * (1.0 + depth2 * 0.5), 0.0, d2);
    
    // Rung bridges
    float rungCell = fract(p.x * uRungFreq + t);
    float rung = smoothstep(0.04, 0.0, abs(p.y - mix(y1, y2, 0.5) * 0.3)) * step(rungCell, 0.2);
    rung *= (1.0 + audioMod * 2.0);
    
    vec3 col = vec3(0.0, 0.7, 0.9) * strand1 * (1.5 + depth1);
    col += vec3(0.9, 0.2, 0.8) * strand2 * (1.5 + depth2);
    col += vec3(0.9, 0.9, 1.0) * rung * 2.0;
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
