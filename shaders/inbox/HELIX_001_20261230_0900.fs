/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A twin strand of glowing helical threads rotates smoothly through space, linked by cross-connecting rungs that flare brightly as they face the viewer.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398165;
    float audioBoost = shapeAudio(uAudioMid);
    
    float c = cos(0.5);
    float s = sin(0.5);
    vec2 p = mat2(c, -s, s, c) * uv;
    
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    float depth1 = cos(p.x * uTwist + t);
    
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    
    float strand = smoothstep(0.04, 0.0, d1) * (0.5 + 0.5 * depth1) + smoothstep(0.04, 0.0, d2) * (0.5 - 0.5 * depth1);
    strand *= (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * (uGlow / (d1 + 0.01)) * strand;
    col += vec3(0.9, 0.1, 0.9) * (uGlow / (d2 + 0.01));
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
