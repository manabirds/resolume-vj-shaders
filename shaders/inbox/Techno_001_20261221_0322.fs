/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uLaserRed", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }, { "NAME": "uCyanAcc", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159265 / 4.0);
    vec2 rotCoord = mat2(cos(t), -sin(t), sin(t), cos(t)) * uv;
    
    vec3 ro = vec3(0.0, 0.0, -3.5);
    vec3 rd = normalize(vec3(rotCoord, 1.2));
    
    float d = 0.0;
    float od = 1e5;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * d;
        p.xy = abs(p.xy) - 0.8;
        float box = max(abs(p.x) - 0.4, abs(p.y) - 0.4);
        float zDist = abs(mod(p.z + TIME * speed * 0.5, 2.0) - 1.0);
        float scene = max(box, 0.1 - zDist);
        if(scene < 0.005 || d > 12.0) break;
        d += scene;
        od = min(od, scene);
    }
    
    vec3 col = vec3(0.0);
    if (d < 12.0) {
        float shade = clamp(1.0 - d * 0.08, 0.0, 1.0);
        vec3 baseMetal = mix(uLaserRed.rgb, uCyanAcc.rgb, 0.5 + 0.5 * sin(d + t));
        col = baseMetal * shade * uGlow * (1.2 + audioBass * 1.5);
    } else {
        float grid = abs(sin(uv.x * 15.0 + t)) * abs(sin(uv.y * 15.0 - t));
        col += uCyanAcc.rgb * pow(grid, 8.0) * 0.3 * (0.5 + audioMed);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
