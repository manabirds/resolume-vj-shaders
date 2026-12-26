/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A towering vertical double-helix spine twists smoothly in pseudo-3D depth, linking front-and-rear glowing strands with quantized molecular rung bridges framed by wide pitch-black edges. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec2 p = uv;
    float aMid = shapeAudio(uAudioMid);
    
    float phase = p.y * uTwist + t;
    float strand1X = 0.25 * sin(phase);
    float strand2X = -0.25 * sin(phase);
    float depth1 = cos(phase);
    float depth2 = -cos(phase);
    
    float d1 = abs(p.x - strand1X);
    float d2 = abs(p.x - strand2X);
    
    float thick1 = uGlow * (1.0 + 0.5 * max(0.0, depth1)) * (1.0 + 2.0 * aMid);
    float thick2 = uGlow * (1.0 + 0.5 * max(0.0, depth2)) * (1.0 + 2.0 * aMid);
    
    float s1 = smoothstep(thick1, 0.0, d1);
    float s2 = smoothstep(thick2, 0.0, d2);
    
    float rungGrid = fract(p.y * uRungFreq - t * 0.5);
    float rung = step(0.85, rungGrid) * step(min(strand1X, strand2X), p.x) * step(p.x, max(strand1X, strand2X));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * s1 + vec3(0.2, 0.4, 1.0) * s2 + vec3(1.0) * rung * 0.8;
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
