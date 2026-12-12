/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float fbmHeight(vec2 p, vec2 tCircle) {
    float h = 0.0;
    mat2 m = mat2(0.8, 0.6, -0.6, 0.8);
    h += sin(p.x * 1.5 + tCircle.x) * cos(p.y * 1.5 + tCircle.y) * 0.5;
    p = m * p * 1.8;
    h += sin(p.x * 2.2 - tCircle.y) * cos(p.y * 2.2 + tCircle.x) * 0.25;
    p = m * p * 2.1;
    h += sin(p.x * 4.0 + tCircle.x * 1.5) * 0.125;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    
    vec2 p = uv * flowScale;
    float eps = 0.015;
    float hCenter = fbmHeight(p, tCircle);
    float hRight  = fbmHeight(p + vec2(eps, 0.0), tCircle);
    float hUp     = fbmHeight(p + vec2(0.0, eps), tCircle);
    
    vec3 N = normalize(vec3((hRight - hCenter) / eps, (hUp - hCenter) / eps, 0.35));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);
    
    // Spherical Studio Reflection Map
    float envY = R.y * 0.5 + 0.5;
    vec3 studioLight = vec3(0.03, 0.04, 0.05);
    studioLight += vec3(0.9, 0.95, 1.0) * smoothstep(0.7, 0.95, sin(R.x * 5.0) * cos(R.y * 5.0));
    studioLight += vec3(0.7, 0.75, 0.8) * pow(envY, 2.0);
    
    // Thin-film Iridescence Sheen
    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (N.z * 1.2 + vec3(0.0, 0.33, 0.67) + loopT * 0.2));
    
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), fresnelPower);
    
    vec3 col = studioLight;
    col = mix(col, rainbow, iridescence * 0.6);
    col += rainbow * fresnel * 1.4 * glowIntensity;
    
    if (hueShift > 0.001) {
        float ang = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(ang) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(ang);
        col = clamp(rot * col, 0.0, 2.0);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
