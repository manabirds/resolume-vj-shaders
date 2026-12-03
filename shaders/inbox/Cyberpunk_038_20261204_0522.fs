/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "intensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "spread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed * 0.5;
    
    vec3 col = vec3(0.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    int beams = int(beamCount);
    for(int i=0; i<16; i++) {
        if(float(i) >= beamCount) break;
        float fi = float(i);
        float angle = (fi / beamCount) * 3.14159 * 2.0 + t;
        float beamA = mod(a - angle + 3.14159, 6.28318) - 3.14159;
        
        float dist = abs(beamA) * r;
        float beam = smoothstep(0.08 * spread, 0.0, dist);
        
        float pulse = sin(t * 4.0 + fi * 1.5) * 0.5 + 0.5;
        float falloff = 1.0 / (r * 2.0 + 0.2);
        
        vec3 colBeam = palette(fi / beamCount + t * 0.1);
        col += colBeam * beam * falloff * (0.5 + 0.5 * pulse) * intensity;
    }
    
    float centerGlow = 0.1 / (r + 0.1) * (0.5 + 0.5 * sin(t * 6.0));
    col += palette(t * 0.2) * centerGlow * intensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}