/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "laserInt", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "pulseFreq", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 2.0;
    
    vec3 col = vec3(0.0);
    
    // Perspective grid tunnel
    vec2 p = uv;
    float dist = abs(p.y);
    if (p.y < 0.0) {
        float z = gridScale / (abs(p.y) + 0.1) + t;
        float x = p.x * z;
        vec2 grid = fract(vec2(x, z)) - 0.5;
        float line = smoothstep(0.1, 0.0, abs(grid.x)) + smoothstep(0.1, 0.0, abs(grid.y));
        
        vec3 baseCol = hsv2rgb(vec3(hueShift + t * 0.05 + abs(p.x) * 0.2, 0.8, 1.0));
        col += baseCol * line * smoothstep(-0.5, 0.0, p.y) * 1.5;
    }
    
    // Volumetric laser beams from center
    for(int i = 0; i < 4; i++) {
        float fi = float(i);
        float angle = t * 0.5 + fi * 1.57;
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, dir));
        float beam = pow(0.01 / (d + 0.01), 1.5) * laserInt;
        float pulse = 0.5 + 0.5 * sin(t * pulseFreq + fi);
        vec3 laserCol = hsv2rgb(vec3(hueShift + 0.3 + fi * 0.2, 0.9, 1.0));
        col += laserCol * beam * pulse;
    }
    
    // Central core glow
    float centerGlow = 0.05 / (length(uv) + 0.05);
    col += hsv2rgb(vec3(hueShift, 0.5, 1.0)) * centerGlow * glowIntensity;
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}