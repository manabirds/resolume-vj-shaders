/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Futuristic Y2K liquid mercury slime flows with domain-warped FBM normals, reflecting a glossy environment with sharp Fresnel rims.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uMetalTint", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float noise(vec2 p) {
    return sin(p.x * 4.0) * cos(p.y * 4.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 q = uv + vec2(noise(uv + t * 0.2), noise(uv - t * 0.2));
    float h = noise(q * 2.0 + t);
    
    vec3 normal = normalize(vec3(dFdx(h), dFdy(h), 0.1));
    vec3 ref = reflect(vec3(0.0, 0.0, -1.0), normal);
    
    vec3 col = vec3(0.5 + 0.5 * ref.x, 0.5 + 0.5 * ref.y, 0.9) * uGlow;
    float fresnel = pow(1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
    col += vec3(1.0) * fresnel * uMetalTint;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
