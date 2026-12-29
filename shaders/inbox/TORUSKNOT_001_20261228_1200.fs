/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A complex 3D parametric (p, q) torus knot rendered as a glowing neon tube tumbles slowly in deep space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    float cosT = cos(t * 0.5), sinT = sin(t * 0.5);
    
    for (int i = 0; i < 40; i++) {
        float phi = float(i) * 0.1570796;
        float r = 0.35 + 0.1 * cos(uKnotQ * phi);
        vec3 p3 = vec3(r * cos(uKnotP * phi), r * sin(uKnotP * phi), 0.15 * sin(uKnotQ * phi));
        
        // Rotate
        float x = p3.x * cosT - p3.z * sinT;
        float z = p3.x * sinT + p3.z * cosT;
        p3.x = x; p3.z = z;
        
        vec2 proj = p3.xy * uScale / (1.0 + p3.z * 0.5);
        float d = length(uv - proj);
        minDist = min(minDist, d);
    }
    
    float tube = uTubeRadius / (minDist + 0.002);
    col += vec3(0.0, 0.9, 1.0) * tube * (1.0 + 1.5 * pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
