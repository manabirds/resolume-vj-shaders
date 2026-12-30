/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 3D parametric (p, q) torus knot neon tube twists through absolute blackness with glowing specular highlights along its spine.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    float bestZ = 0.0;
    
    // Constant loop for 3D parametric curve sampling
    for(int i = 0; i < 40; i++) {
        float phi = float(i) * 0.15707963;
        float r = 0.5 + 0.1 * cos(uKnotQ * phi + t);
        vec3 p = vec3(
            r * cos(uKnotP * phi),
            r * sin(uKnotP * phi),
            0.2 * sin(uKnotQ * phi - t)
        );
        
        // 3D Rotation matrix application
        float c = cos(t * 0.5), s = sin(t * 0.5);
        p.xz = mat2(c, -s, s, c) * p.xz;
        
        vec2 proj = p.xy / (p.z + 2.5);
        float d = length(uv - proj);
        if(d < minDist) {
            minDist = d;
            bestZ = p.z;
        }
    }
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float tube = smoothstep(uTubeRadius + audioBoost * 0.01, 0.0, minDist);
    
    col += vec3(0.0, 0.9, 1.0) * tube * (1.5 + bestZ);
    col += vec3(0.8, 0.1, 1.0) * smoothstep(uTubeRadius * 2.0, 0.0, minDist) * 0.5;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
