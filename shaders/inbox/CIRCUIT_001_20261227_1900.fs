/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex procedural PCB trace networks illuminate with glowing electrical pulses that branch and navigate across copper-path junctions.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uCenterDim", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = abs(uv) * uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    float h = fract(sin(dot(ip, vec2(12.9898, 78.233))) * 43758.5453);
    
    float d1 = abs(fp.x);
    float d2 = abs(fp.y);
    float trace = min(d1, d2);
    float aa = max(fwidth(trace), 1e-4);
    float line = smoothstep(0.08 + uTraceDensity * 0.05, 0.03, trace);
    
    float packetPos = mod(h * 10.0 + t * uPacketRate + shapeAudio(uAudioLow) * 2.0, 1.0);
    float packet = smoothstep(0.15, 0.0, abs((d1 < d2 ? fp.y : fp.x)) - (packetPos - 0.5));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * line * uGlow;
    col += vec3(1.0, 0.1, 0.8) * packet * line * (1.0 + shapeAudio(uAudioMid) * 3.0);
    
    if (uCenterDim) {
        float centerMask = smoothstep(0.1, 0.5, length(uv));
        col *= centerMask;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
