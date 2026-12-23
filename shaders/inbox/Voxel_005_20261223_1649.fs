/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Voxel Isometric Wave - Main Visual", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "elevation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 p = uv * scale;
    p.y += t * 2.0;
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float wave = sin(ip.x * 0.5 + t) * cos(ip.y * 0.5 - t) * elevation;
    float dist = length(fp);
    
    vec3 col = vec3(0.0);
    if (dist < 0.4) {
        float height = wave + audioBass * 0.5;
        vec3 baseCol = vec3(0.1, 0.8 + 0.2 * sin(hueShift * 6.28 + ip.x), 1.0);
        col = baseCol * (0.3 + abs(height) * 2.0) * glowIntensity;
        
        // Edge highlight
        if (abs(fp.x) > 0.35 || abs(fp.y) > 0.35) {
            col = vec3(0.0, 1.0, 0.9) * 1.5;
        }
    }
    
    gl_FragColor = vec4(col, 1.0);
}
