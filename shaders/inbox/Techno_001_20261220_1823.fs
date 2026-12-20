/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] }
  ]
}*/
float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    float dO = 0.0;
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 30; i++) {
        vec3 p = ro + rd * dO;
        p.z = mod(p.z + t * 2.0, 4.0) - 2.0;
        
        float box1 = sdBox(p - vec3(1.2, 0.0, 0.0), vec3(0.4, 2.0, 0.5));
        float box2 = sdBox(p - vec3(-1.2, 0.0, 0.0), vec3(0.4, 2.0, 0.5));
        float d = min(box1, box2);
        
        if (d < 0.01) {
            vec3 lightPos = vec3(sin(t) * 1.5, cos(t) * 1.5, p.z - 0.5);
            vec3 l = normalize(lightPos - p);
            float diff = max(dot(l, vec3(0,0,-1)), 0.1);
            col = vec3(0.2, 0.23, 0.25) * diff;
            break;
        }
        dO += d * 0.7;
        if (dO > 10.0) break;
    }
    
    float laser = smoothstep(0.015, 0.0, abs(uv.x - sin(t + uv.y * 2.0) * 0.3));
    laser += pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    col += primaryColor.rgb * laser * laserGlow;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
