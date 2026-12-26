/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A 3D parametric torus knot tube loops through space with bright neon illumination, casting a clean silhouette over an absolute black field. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    uv /= uScale;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float minDist = 10.0;
    for(int i = 0; i < 40; i++) {
        float theta = float(i) * 0.15707 + t;
        float r = 0.5 + 0.1 * cos(uKnotQ * theta);
        vec3 p3 = vec3(r * cos(uKnotP * theta), r * sin(uKnotP * theta), 0.2 * sin(uKnotQ * theta));
        
        mat2 rotX = mat2(cos(t), -sin(t), sin(t), cos(t));
        p3.yz = rotX * p3.yz;
        
        float d = length(uv - p3.xy);
        minDist = min(minDist, d);
    }
    
    float tube = smoothstep(uTubeRadius * (1.0 + audioMod * 0.5), 0.0, minDist);
    vec3 col = vec3(0.0, 0.9, 1.0) * tube * 2.5;
    col /= (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
