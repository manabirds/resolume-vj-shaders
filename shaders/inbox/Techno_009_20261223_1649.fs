/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Heavy brutalist industrial gate and circuit panels", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "specular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    vec2 p = uv * scale;
    p.y += t;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float box = max(abs(fp.x), abs(fp.y));
    float panel = smoothstep(0.48, 0.45, box);
    
    vec3 col = vec3(0.1, 0.12, 0.15) * panel;
    
    // Neon rim accents
    if (box > 0.42 && box < 0.48) {
        col = vec3(1.0, 0.2, 0.1) * glowIntensity * specular;
    }
    
    // Center core cutout safety
    if (length(uv) < 0.25) {
        col += vec3(0.0, 0.8, 1.0) * (0.5 + 0.5 * sin(t * 4.0));
    }
    
    gl_FragColor = vec4(col, 1.0);
}
