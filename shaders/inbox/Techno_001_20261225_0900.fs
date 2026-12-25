/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Heavy industrial brutalist 3D SDF structures with metallic reflections and laser neon highlights.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSpecular", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 ro = vec3(0.0, 0.0, -2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    vec3 p = ro;
    bool hit = false;
    
    for(int i=0; i<32; i++) {
        p = ro + rd * d;
        float dz = mod(p.z + t, 4.0) - 2.0;
        float box = max(abs(p.x) - 1.2, abs(dz) - 0.4);
        box = max(box, -(abs(p.x) - 0.8));
        
        if(box < 0.01) {
            hit = true;
            break;
        }
        d += box;
        if(d > 10.0) break;
    }
    
    vec3 col = vec3(0.05);
    if(hit) {
        vec3 normal = normalize(vec3(sin(p.x * 3.0), cos(p.y * 3.0), 1.0));
        vec3 lightDir = normalize(vec3(cos(t), sin(t), -1.0));
        float diff = max(dot(normal, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, normal), -rd), 0.0), 16.0) * uSpecular;
        
        col = vec3(0.1, 0.12, 0.15) * diff + vec3(1.0, 0.2, 0.1) * spec;
        col += vec3(0.02 * d);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
