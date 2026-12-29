/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural PCB trace and data pulse network", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    vec2 q = abs(uv);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 grid = q * uTraceDensity;
    vec2 ip = floor(grid);
    vec2 fp = fract(grid) - 0.5;
    
    float h = hash(ip);
    float d = min(abs(fp.x), abs(fp.y));
    
    float line = 0.01 / (d + 0.005) * step(0.3, h);
    float pulse = step(0.8, sin(h * 10.0 + t * 6.2831 * uPacketRate + audio * 5.0));
    
    vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow + vec3(1.0, 0.2, 0.8) * line * pulse * 2.0;
    col *= (1.0 - uCenterDim * smoothstep(0.8, 0.1, length(uv)));
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
