/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Two glowing DNA-like strands twist upward in a double helix formation, connected by rhythmic horizontal pulses of light.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Diagonal tilt transformation
    vec2 p = vec2(uv.x * 0.707 - uv.y * 0.707, uv.x * 0.707 + uv.y * 0.707);
    
    float phase = p.x * uTwist + t;
    float y1 = sin(phase);
    float y2 = -y1;
    float depth1 = cos(phase);
    float depth2 = -depth1;
    
    float dist1 = abs(p.y - y1);
    float dist2 = abs(p.y - y2);
    
    float strand1 = uGlow / (dist1 + 0.005) * (0.6 + 0.4 * depth1);
    float strand2 = uGlow / (dist2 + 0.005) * (0.6 + 0.4 * depth2);
    
    float rungGrid = fract(p.x * uRungFreq + t * 2.0);
    float rungMask = smoothstep(0.4, 0.5, rungGrid) * (1.0 - smoothstep(0.5, 0.6, rungGrid));
    float rungBetween = step(p.y, max(y1, y2)) * step(min(y1, y2), p.y);
    float rung = rungMask * rungBetween * (0.5 + 1.5 * audioPulse) * uGlow * 15.0;
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * strand1;
    col += vec3(0.2, 1.0, 0.6) * strand2;
    col += vec3(0.8, 0.9, 1.0) * rung;
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float edgeFade = smoothstep(1.15, 0.75, abs(uv.x));
    col *= edgeFade;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
