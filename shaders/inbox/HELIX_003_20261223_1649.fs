/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double-helix strands and bridge rungs for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Diagonal axis rotation
    float c = 0.8, s = 0.6;
    mat2 rot = mat2(c, -s, s, c);
    vec2 p = rot * uv;
    
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    float depth1 = cos(p.x * uTwist + t);
    float depth2 = -depth1;
    
    float dStrand1 = abs(p.y - y1 * 0.4);
    float dStrand2 = abs(p.y - y2 * 0.4);
    
    float strand1 = uGlow / (dStrand1 + 0.005) * (0.5 + 0.5 * depth1);
    float strand2 = uGlow / (dStrand2 + 0.005) * (0.5 + 0.5 * depth2);
    
    // Rung bridges
    float rungGrid = fract(p.x * uRungFreq + t);
    float rung = 0.0;
    if (rungGrid < 0.15 && p.y > min(y1, y2)*0.4 && p.y < max(y1, y2)*0.4) {
        rung = 1.0;
    }
    rung *= (1.0 + audioM * 3.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * strand1 + vec3(0.2, 1.0, 0.6) * strand2 + vec3(1.0) * rung * 0.8;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
